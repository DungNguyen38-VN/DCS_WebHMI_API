using DCS_WebHMI.Report.Models;
using Microsoft.Extensions.Logging;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text.Json;
using System.Threading.Tasks;
using Volo.Abp.DependencyInience;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Report.Template;

public class ReportTemplateManager : IReportTemplateManager, ISingletonDependency
{
    private readonly ConcurrentDictionary<string, ReportConfiguration> _templates = new();
    private readonly ILogger<ReportTemplateManager> _logger;
    private readonly string _templatePath;

    public ReportTemplateManager(ILogger<ReportTemplateManager> logger)
    {
        _logger = logger;
        _templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReportTemplates");

        if (!Directory.Exists(_templatePath))
        {
            Directory.CreateDirectory(_templatePath);
        }
    }

    public async Task LoadTemplatesAsync()
    {
        try
        {
            var templateFiles = Directory.GetFiles(_templatePath, "*.json");

            foreach (var file in templateFiles)
            {
                var templateName = Path.GetFileNameWithoutExtension(file);
                var json = await File.ReadAllTextAsync(file);
                var config = JsonSerializer.Deserialize<ReportConfiguration>(json);

                if (config != null)
                {
                    _templates[templateName] = config;
                    _logger.LogInformation($"Loaded template: {templateName}");
                }
            }

            // 确保基础模板一定存在
            await CreateBaseTemplateAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load templates");
            throw;
        }
    }

    public Task<ReportConfiguration> GetTemplateAsync(string templateName)
    {
        if (_templates.TryGetValue(templateName, out var config))
        {
            return Task.FromResult(config);
        }

        throw new ArgumentException($"Template '{templateName}' not found");
    }

    public async Task SaveTemplateAsync(string templateName, ReportConfiguration config)
    {
        var filePath = Path.Combine(_templatePath, $"{templateName}.json");
        var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(filePath, json);

        _templates[templateName] = config;
        _logger.LogInformation($"Saved template: {templateName}");
    }

    public Task<List<string>> GetAvailableTemplatesAsync()
    {
        return Task.FromResult(_templates.Keys.ToList());
    }

    public Task<bool> TemplateExistsAsync(string templateName)
    {
        return Task.FromResult(_templates.ContainsKey(templateName));
    }

    public Task DeleteTemplateAsync(string templateName)
    {
        var filePath = Path.Combine(_templatePath, $"{templateName}.json");

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        _templates.TryRemove(templateName, out _);
        _logger.LogInformation($"Deleted template: {templateName}");

        return Task.CompletedTask;
    }

    // ====================== 你要的 基础模板 ======================
    private async Task CreateBaseTemplateAsync()
    {
        if (_templates.ContainsKey("BaseTemplate"))
            return;

        var baseConfig = new ReportConfiguration
        {
            Page = new PageConfig
            {
                Size = ReportPageSize.A4,
                Orientation = ReportOrientation.Portrait,
                Margins = new MarginsConfig
                {
                    Left = 25,
                    Right = 25,
                    Top = 20,
                    Bottom = 20
                }
            },

            // ========== 页眉：左Logo | 中项目名 | 右公司Logo ==========
            Header = new HeaderConfig
            {
                Height = 80,
                ShowDivider = true,
                DividerThickness = 1,

                Left = new HeaderSection
                {
                    Elements = new List<ContentElement>
                    {
                        new ContentElement
                        {
                            Type = ReportContentType.Image,
                            ImageConfig = new ImageConfig
                            {
                                Source = "customer_logo.png",
                                Width = 70,
                                Height = 70,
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
                                Content = "{{ProjectName}}", // 项目名称占位符
                                FontSize = 20,
                                FontWeight = ReportFontWeight.Bold,
                                Alignment = ReportTextAlignment.Center,
                                Color = "#2c3e50"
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
                                Source = "company_logo.png",
                                Width = 70,
                                Height = 70,
                                Alignment = ReportImageAlignment.Right
                            }
                        }
                    }
                }
            },

            // ========== 页脚：中间页码 | 右侧时间 ==========
            Footer = new FooterConfig
            {
                Height = 40,
                ShowDivider = true,
                DividerThickness = 1,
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

            // 正文空，留给子报表扩展
            ContentSections = new List<ContentSection>()
        };

        await SaveTemplateAsync("BaseTemplate", baseConfig);
        _logger.LogInformation("BaseTemplate 已创建");
    }

    // 保留你原来的默认模板
    private async Task CreateDefaultReportAsync()
    {
        if (_templates.ContainsKey("DefaultReport"))
            return;

        var defaultConfig = new ReportConfiguration
        {
            Header = new HeaderConfig
            {
                Height = 80,
                Left = new HeaderSection
                {
                    Elements = new List<ContentElement>
                    {
                        new()
                        {
                            Type = ReportContentType.Image,
                            ImageConfig = new ImageConfig { Source = "logo.png", Width = 50, Height = 50 }
                        }
                    }
                },
                Center = new HeaderSection
                {
                    Elements = new List<ContentElement>
                    {
                        new()
                        {
                            Type = ReportContentType.Text,
                            TextConfig
                            {
                                Content = "DCS WebHMI 报表系统",
                                FontSize = 18,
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
                        new()
                        {
                            Type = ReportContentType.Text,
                            TextConfig
                            {
                                Content = "{{GeneratedTime:yyyy-MM-dd HH:mm:ss}}",
                                FontSize = 10,
                                Alignment = ReportTextAlignment.Right
                            }
                        }
                    }
                }
            },
            Footer = new FooterConfig
            {
                Height = 50,
                ShowPageNumbers = true,
                PageNumberFormat = "第 {current} 页 / 共 {total} 页"
            },
            ContentSections = new List<ContentSection>()
        };

        await SaveTemplateAsync("DefaultReport", defaultConfig);
    }
}