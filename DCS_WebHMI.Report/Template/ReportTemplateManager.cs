using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using DCS_WebHMI.Report.Models;

namespace DCS_WebHMI.Report.Template
{
    public class ReportTemplateManager : IReportTemplateManager, ISingletonDependency
    {
        private readonly ConcurrentDictionary<string, ReportConfiguration> _templates = new();
        private readonly ILogger<ReportTemplateManager> _logger;
        private readonly string _templatePath;
        private FileSystemWatcher _watcher;

        public ReportTemplateManager(ILogger<ReportTemplateManager> logger)
        {
            _logger = logger;
            _templatePath = Path.Combine(AppContext.BaseDirectory, "ReportTemplates");

            if (!Directory.Exists(_templatePath))
            {
                Directory.CreateDirectory(_templatePath);
            }

            InitializeTemplateWatcher();
        }

        #region 热重载监控
        private void InitializeTemplateWatcher()
        {
            try
            {
                _watcher = new FileSystemWatcher(_templatePath, "*.json")
                {
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.CreationTime,
                    EnableRaisingEvents = true
                };

                // 🔥 修复：用 async void 包装，避免 Cannot await 'void'
                _watcher.Changed += async (s, e) => await OnTemplateChanged(e);
                _watcher.Created += async (s, e) => await OnTemplateChanged(e);
                _watcher.Deleted += (s, e) => OnTemplateDeleted(e);
                _watcher.Renamed += async (s, e) => await OnTemplateChanged(e);

                _logger.LogInformation("✅ 模板热重载已启动: " + _templatePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "初始化模板监控失败");
            }
        }

        private async Task OnTemplateChanged(FileSystemEventArgs e)
        {
            try
            {
                await Task.Delay(100); // 等待文件释放
                var fileName = e.Name;
                if (string.IsNullOrEmpty(fileName)) return;

                var filePath = Path.Combine(_templatePath, fileName);
                if (!File.Exists(filePath)) return;

                var json = await File.ReadAllTextAsync(filePath);
                var config = JsonSerializer.Deserialize<ReportConfiguration>(json);
                if (config == null) return;

                var name = Path.GetFileNameWithoutExtension(fileName);
                _templates.AddOrUpdate(name, config, (_, _) => config);
                _logger.LogInformation($"✅ 热重载成功: {name}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "热重载失败");
            }
        }

        private void OnTemplateDeleted(FileSystemEventArgs e)
        {
            try
            {
                var name = Path.GetFileNameWithoutExtension(e.Name);
                _templates.TryRemove(name, out _);
                _logger.LogInformation($" 模板已删除: {name}");
            }
            catch { }
        }
        #endregion

        #region 加载所有模板
        public async Task LoadTemplatesAsync()
        {
            try
            {
                _templates.Clear();
                var files = Directory.GetFiles(_templatePath, "*.json");

                foreach (var file in files)
                {
                    var name = Path.GetFileNameWithoutExtension(file);
                    var json = await File.ReadAllTextAsync(file);
                    var cfg = JsonSerializer.Deserialize<ReportConfiguration>(json);
                    if (cfg != null)
                        _templates[name] = cfg;
                }

                await CreateBaseTemplateIfNotExists();
                _logger.LogInformation("✅ 所有模板加载完成");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "加载模板失败");
                throw;
            }
        }
        #endregion

        #region 获取模板（内存缓存）
        public Task<ReportConfiguration> GetTemplateAsync(string templateName)
        {
            if (_templates.TryGetValue(templateName, out var cfg))
                return Task.FromResult(cfg);

            throw new KeyNotFoundException($"模板不存在: {templateName}");
        }
        #endregion

        #region 保存模板
        public async Task SaveTemplateAsync(string templateName, ReportConfiguration config)
        {
            var path = Path.Combine(_templatePath, $"{templateName}.json");
            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(path, json);
            _templates[templateName] = config;
            _logger.LogInformation($"✅ 模板已保存: {templateName}");
        }
        #endregion

        #region 工具方法
        public Task<List<string>> GetAvailableTemplatesAsync()
        {
            return Task.FromResult(_templates.Keys.ToList());
        }

        public Task<bool> TemplateExistsAsync(string templateName)
        {
            return Task.FromResult(_templates.ContainsKey(templateName));
        }

        public async Task DeleteTemplateAsync(string templateName)
        {
            var path = Path.Combine(_templatePath, $"{templateName}.json");
            if (File.Exists(path))
            {
                await Task.Run(() => File.Delete(path));
            }
            _templates.TryRemove(templateName, out _);
        }
        #endregion

        #region 自动创建基础模板
        private async Task CreateBaseTemplateIfNotExists()
        {
            if (_templates.ContainsKey("BaseTemplate"))
                return;

            var cfg = new ReportConfiguration
            {
                Page = new PageConfig
                {
                    Size = ReportPageSize.A4,
                    Orientation = ReportOrientation.Portrait,
                    Margins = new Margins { Left = 25, Right = 25, Top = 20, Bottom = 20 }
                },

                Header = new HeaderConfig
                {
                    Height = 80,
                    ShowDivider = true,
                    DividerColor = System.Drawing.Color.Gray,
                    DividerThickness = 0.5,
                    Left = new HeaderSection
                    {
                        Elements = new List<ContentElement>
                        {
                            new ContentElement
                            {
                                Type = ReportContentType.Image,
                                ImageConfig = new ImageConfig
                                {
                                    Source = "C:/logo/customer.jpg",
                                    WidthCm = 4,
                                    HeightCm = 2,
                                    MaintainAspectRatio = true,
                                    Alignment = ReportImageAlignment.Left
                                }
                            }
                        }
                    },
                    Center = new HeaderSection
                    {
                        Elements = new List<ContentElement>
                        {
                            new ContentElement
                            {
                                Type = ReportContentType.Text,
                                TextConfig = new TextConfig
                                {
                                    Content = "卓立PLTCM",
                                    FontSize = 20,
                                    FontWeight = ReportFontWeight.Bold,
                                    Alignment = ReportTextAlignment.Center
                                }
                            }
                        }
                    },
                    Right = new HeaderSection
                    {
                        Elements = new List<ContentElement>
                        {
                            new ContentElement
                            {
                                Type = ReportContentType.Image,
                                ImageConfig = new ImageConfig
                                {
                                    Source = "C:/logo/PT logo.jpg",
                                    WidthCm = 4,
                                    HeightCm = 2,
                                    MaintainAspectRatio = true,
                                    Alignment = ReportImageAlignment.Right
                                }
                            }
                        }
                    }
                },

                Footer = new FooterConfig
                {
                    Height = 40,
                    ShowDivider = true,
                    ShowPageNumbers = true,
                    PageNumberFormat = "第 {current} 页 / 共 {total} 页",
                    AdditionalElements = new List<ContentElement>
                    {
                        new ContentElement
                        {
                            Type = ReportContentType.Text,
                            TextConfig = new TextConfig
                            {
                                Content = "生成时间：{{GeneratedTime}}",
                                FontSize = 10,
                                Alignment = ReportTextAlignment.Right
                            }
                        }
                    }
                },

                ContentSections = new List<ContentSection>()
            };

            await SaveTemplateAsync("BaseTemplate", cfg);
        }
        #endregion
    }
}