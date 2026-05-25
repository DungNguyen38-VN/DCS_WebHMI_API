// DCS_WebHMI.Domain/ADH/Cache/GracefulShutdownService.cs
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Cache.ADH
{
    /// <summary>
    /// 优雅关闭服务 - 确保系统关闭时保存缓存
    /// </summary>
    public class GracefulShutdownService : IHostedService, ITransientDependency
    {
        private readonly CachePersistenceService _cachePersistence;
        private readonly ILogger<GracefulShutdownService> _logger;
        private readonly IHostApplicationLifetime _applicationLifetime;

        // 超时时间（秒）
        private const int SHUTDOWN_TIMEOUT_SECONDS = 30;

        public GracefulShutdownService(
            CachePersistenceService cachePersistence,
            ILogger<GracefulShutdownService> logger,
            IHostApplicationLifetime applicationLifetime)
        {
            _cachePersistence = cachePersistence;
            _logger = logger;
            _applicationLifetime = applicationLifetime;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("优雅关闭服务已启动");

            // 注册关闭事件（多种方式确保捕获）
            AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
            Console.CancelKeyPress += OnCancelKeyPress;

            // 注册 IHostApplicationLifetime 关闭事件
            _applicationLifetime.ApplicationStopping.Register(OnApplicationStopping);

            await Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("优雅关闭服务正在停止...");

            // 正常关闭时保存缓存
            await SaveCacheWithTimeoutAsync();

            // 取消事件注册
            AppDomain.CurrentDomain.ProcessExit -= OnProcessExit;
            Console.CancelKeyPress -= OnCancelKeyPress;
        }

        /// <summary>
        /// 应用停止事件（由 IHostApplicationLifetime 触发）
        /// </summary>
        private async void OnApplicationStopping()
        {
            _logger.LogWarning("检测到应用正在停止，开始保存缓存...");
            await SaveCacheWithTimeoutAsync();
        }

        /// <summary>
        /// 进程退出事件（最后的保障）
        /// </summary>
        private async void OnProcessExit(object sender, EventArgs e)
        {
            _logger.LogWarning("检测到进程退出，尝试保存缓存...");
            await SaveCacheWithTimeoutAsync();
        }

        /// <summary>
        /// Ctrl+C 中断事件
        /// </summary>
        private async void OnCancelKeyPress(object sender, ConsoleCancelEventArgs e)
        {
            _logger.LogWarning("检测到 Ctrl+C 中断，开始保存缓存...");
            e.Cancel = true; // 延迟退出，给保存缓存留时间

            await SaveCacheWithTimeoutAsync();

            // 保存完成后退出
            Environment.Exit(0);
        }

        /// <summary>
        /// 带超时的缓存保存
        /// </summary>
        private async Task SaveCacheWithTimeoutAsync()
        {
            try
            {
                // 使用超时控制，避免无限等待
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(SHUTDOWN_TIMEOUT_SECONDS));

                var saveTask = _cachePersistence.PersistCacheOnShutdownAsync();
                var completedTask = await Task.WhenAny(saveTask, Task.Delay(SHUTDOWN_TIMEOUT_SECONDS * 1000, cts.Token));

                if (completedTask == saveTask)
                {
                    await saveTask; // 等待完成
                    _logger.LogInformation("缓存保存成功完成");
                }
                else
                {
                    _logger.LogWarning("缓存保存超时（{Timeout}秒），强制退出", SHUTDOWN_TIMEOUT_SECONDS);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "保存缓存时发生错误");
            }
        }
    }
}