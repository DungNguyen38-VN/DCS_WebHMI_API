// DCS_WebHMI.Domain/ADH/DatabaseChangeListener.cs
using DCS_WebHMI.Cache.ADH;
using DCS_WebHMI.EntityFrameworkCore.ADH;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.ADH
{
    /// <summary>
    /// 数据库变更监听服务（使用 Oracle 的 Change Notification）
    /// </summary>
    public class DatabaseChangeListener : BackgroundService, ITransientDependency
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DatabaseChangeListener> _logger;
        private OracleDependency _dependency;
        private OracleConnection _connection;

        public DatabaseChangeListener(
            IServiceProvider serviceProvider,
            ILogger<DatabaseChangeListener> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("启动数据库变更监听...");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var adhContext = scope.ServiceProvider.GetRequiredService<ADHContext>();
                var connectionString = adhContext.Database.GetConnectionString();

                // 创建并保持连接
                _connection = new OracleConnection(connectionString);
                await _connection.OpenAsync(stoppingToken);

                // 测试连接
                using var testCommand = _connection.CreateCommand();
                testCommand.CommandText = "SELECT 1 FROM DUAL";
                await testCommand.ExecuteScalarAsync(stoppingToken);

                // 创建监听命令
                using var command = new OracleCommand(
                    "SELECT REC_ID, VARNAME FROM ADH.ADH_RADO WHERE ROWNUM <= 1",
                    _connection);
                command.AddRowid = true;

                // 创建 OracleDependency 并绑定命令
                _dependency = new OracleDependency(command);
                _dependency.OnChange += OnDatabaseChange;

                // 执行命令开始监听
                using var reader = await command.ExecuteReaderAsync(stoppingToken);

                _logger.LogInformation("数据库变更监听已启动，正在监听 ADH.ADH_RADO 表");
            }
            catch (OracleException orex)
            {
                _logger.LogError(orex, "Oracle数据库操作异常");
                await RetryWithBackoffAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "启动监听服务发生致命错误");
            }
        }

        private async Task RetryWithBackoffAsync(CancellationToken stoppingToken)
        {
            var retryCount = 0;
            var maxRetries = 3;

            while (retryCount < maxRetries && !stoppingToken.IsCancellationRequested)
            {
                try
                {
                    retryCount++;
                    var delaySeconds = Math.Pow(2, retryCount);

                    _logger.LogInformation("第 {RetryCount} 次重试连接，等待 {Delay} 秒...", retryCount, delaySeconds);
                    await Task.Delay(TimeSpan.FromSeconds(delaySeconds), stoppingToken);

                    using var scope = _serviceProvider.CreateScope();
                    var adhContext = scope.ServiceProvider.GetRequiredService<ADHContext>();
                    var connectionString = adhContext.Database.GetConnectionString();

                    await RetryConnectionAsync(connectionString);

                    _logger.LogInformation("重试连接成功");

                    // 重新启动监听
                    await ExecuteAsync(stoppingToken);
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "第 {RetryCount} 次重试失败", retryCount);
                    if (retryCount >= maxRetries)
                    {
                        _logger.LogError("达到最大重试次数，监听服务启动失败");
                    }
                }
            }
        }

        private async Task RetryConnectionAsync(string connectionString)
        {
            using var testConn = new OracleConnection(connectionString);
            await testConn.OpenAsync();
            await testConn.CloseAsync();
        }

        /// <summary>
        /// 数据库变更事件处理
        /// 注意：eventArgs.Details 是 DataTable 类型，不是 OracleNotificationDetail 集合
        /// </summary>
        private async void OnDatabaseChange(object sender, OracleNotificationEventArgs e)
        {
            _logger.LogInformation("检测到数据库变更通知");

            try
            {
                // 检查变更详情
                if (e?.Details == null)
                {
                    _logger.LogWarning("变更详情为空");
                    return;
                }

                using var scope = _serviceProvider.CreateScope();
                var cacheUpdateService = scope.ServiceProvider.GetRequiredService<IADHCacheUpdateService>();
                var adhContext = scope.ServiceProvider.GetRequiredService<ADHContext>();

                // e.Details 是 DataTable 类型，包含变更的行信息
                // DataTable 包含以下列：ResourceName, Info, Rowid, QueryId
                var detailsTable = e.Details as DataTable;
                if (detailsTable == null || detailsTable.Rows.Count == 0)
                {
                    _logger.LogWarning("变更详情数据表为空");
                    return;
                }

                _logger.LogDebug("收到 {RowCount} 行变更详情", detailsTable.Rows.Count);

                // 遍历每一行变更
                foreach (DataRow row in detailsTable.Rows)
                {
                    try
                    {
                        // 获取变更信息
                        var resourceName = row["ResourceName"]?.ToString();
                        var infoValue = row["Info"];
                        var rowId = row["Rowid"]?.ToString();
                        var queryId = row["QueryId"] != DBNull.Value ? Convert.ToInt64(row["QueryId"]) : 0;

                        // 解析操作类型
                        var operation = GetOperationType(infoValue);

                        _logger.LogDebug("变更详情 - 表: {ResourceName}, 操作: {Operation}, ROWID: {RowId}, QueryId: {QueryId}",
                            resourceName, operation, rowId, queryId);

                        // 只处理 INSERT 操作
                        if (operation == "Insert" && !string.IsNullOrEmpty(rowId))
                        {
                            await ProcessInsertedRowAsync(adhContext, cacheUpdateService, rowId);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "处理单行变更详情失败");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "处理数据库变更失败");
            }
        }

        /// <summary>
        /// 获取操作类型
        /// </summary>
        private string GetOperationType(object infoValue)
        {
            if (infoValue == null) return "Unknown";

            // OracleNotificationInfo 枚举值
            // 根据 Oracle 文档，Info 属性是 OracleNotificationInfo 枚举类型[citation:1]
            try
            {
                // 尝试转换为整数
                if (infoValue is int intValue)
                {
                    return intValue switch
                    {
                        1 => "Insert",
                        2 => "Update",
                        3 => "Delete",
                        4 => "Alter",
                        5 => "Drop",
                        _ => $"Unknown({intValue})"
                    };
                }

                // 尝试转换为字符串
                return infoValue.ToString();
            }
            catch
            {
                return infoValue.ToString();
            }
        }

        /// <summary>
        /// 处理插入的行
        /// </summary>
        private async Task ProcessInsertedRowAsync(
            ADHContext adhContext,
            IADHCacheUpdateService cacheUpdateService,
            string rowId)
        {
            try
            {
                _logger.LogDebug("处理新增行: ROWID={RowId}", rowId);

                // 根据 ROWID 查询 REC_ID
                // ROWID 是 Oracle 的物理行标识符，需要查询获取 REC_ID
                var sql = $"SELECT REC_ID FROM ADH.ADH_RADO WHERE ROWID = '{rowId.Replace("'", "''")}'";

                using var command = adhContext.Database.GetDbConnection().CreateCommand();
                command.CommandText = sql;

                if (command.Connection?.State != ConnectionState.Open)
                {
                    await command.Connection?.OpenAsync();
                }

                var recIdObj = await command.ExecuteScalarAsync();

                if (recIdObj != null && long.TryParse(recIdObj.ToString(), out var recId))
                {
                    // 查询对应的 ADO 记录
                    var adoRecord = await adhContext.ADH_ADOs
                        .AsNoTracking()
                        .Where(a => a.REC_ID == recId)
                        .Select(a => new
                        {
                            a.ADO_EXTERNAL_ID,
                            a.ADO_NAME
                        })
                        .FirstOrDefaultAsync();

                    if (adoRecord != null && !string.IsNullOrEmpty(adoRecord.ADO_EXTERNAL_ID))
                    {
                        await cacheUpdateService.OnNewDataReceivedAsync(
                            adoRecord.ADO_EXTERNAL_ID,
                            adoRecord.ADO_NAME);

                        _logger.LogInformation("新增数据已处理: REC_ID={RecId}, 钢卷={ExCoilId}, 测量点={MeasurementName}",
                            recId, adoRecord.ADO_EXTERNAL_ID, adoRecord.ADO_NAME);
                    }
                    else
                    {
                        _logger.LogDebug("未找到对应的 ADO 记录: REC_ID={RecId}", recId);
                    }
                }
                else
                {
                    _logger.LogDebug("无法解析 REC_ID: ROWID={RowId}", rowId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "处理新增行失败: ROWID={RowId}", rowId);
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("停止数据库变更监听");

            try
            {
                // 移除事件处理器
                if (_dependency != null)
                {
                    _dependency.OnChange -= OnDatabaseChange;

                    // 尝试移除注册
                    try
                    {
                        if (_connection != null && _connection.State == ConnectionState.Open)
                        {
                            _dependency.RemoveRegistration(_connection);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "移除依赖注册失败");
                    }

                    _dependency = null;
                }

                // 关闭连接
                if (_connection != null)
                {
                    _connection.Close();
                    _connection.Dispose();
                    _connection = null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "停止监听服务时发生异常");
            }

            await base.StopAsync(cancellationToken);
        }

        public override void Dispose()
        {
            if (_dependency is IDisposable disposable)
            {
                disposable.Dispose();
            }
            _connection?.Dispose();
            base.Dispose();
        }
    }
}