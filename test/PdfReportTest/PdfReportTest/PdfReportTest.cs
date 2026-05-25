using DCS_WebHMI.Report;
using DCS_WebHMI.Report.Fonts;
using DCS_WebHMI.Report.Models;
using DCS_WebHMI.Report.Template;
using Microsoft.Extensions.Logging;
using PdfSharp.Fonts;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DCS_WebHMI.Test
{
    public static class PdfReportTest
    {
        public static async Task RunFullPdfGenerationTest()
        {
            // 正确注册字体（PDFSharp 6.2.4 专用）
            GlobalFontSettings.FontResolver = new UniversalFontResolver();
            try
            {
                Console.WriteLine("=== 开始 PDF 报表生成测试 ===");

                var loggerFactory = new LoggerFactory();
                var templateLogger = loggerFactory.CreateLogger<ReportTemplateManager>();
                var pdfLogger = loggerFactory.CreateLogger<MigraDocPdfReportGenerator>();

                var templateManager = new ReportTemplateManager(templateLogger);
                await templateManager.LoadTemplatesAsync();

                await CreateMonthReportTemplateIfNotExists(templateManager);

                var pdfGenerator = new MigraDocPdfReportGenerator(templateManager, pdfLogger);

                var reportData = BuildTestReportData();

                Console.WriteLine("正在 使用【内存模板】生成...");
                byte[] pdfBytes = await pdfGenerator.GenerateAsync(reportData);

                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string outputPath = Path.Combine(desktop, "MonthReport_Test.pdf");
                await File.WriteAllBytesAsync(outputPath, pdfBytes);

                Console.WriteLine($"✅ PDF 生成完成！路径：{outputPath}");
                Console.WriteLine("=== 测试结束 ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 生成失败：{ex}");
            }
        }

        private static async Task CreateMonthReportTemplateIfNotExists(IReportTemplateManager manager)
        {
            bool exists = await manager.TemplateExistsAsync("MonthReport");
            if (exists)
            {
                Console.WriteLine("✅ MonthReport 模板已存在");
                return;
            }

            var template = new ReportConfiguration
            {
                Page = new PageConfig
                {
                    Size = ReportPageSize.A4,
                    Orientation = ReportOrientation.Portrait,
                    Margins = new Margins { Top = 20, Bottom = 25, Left = 25, Right = 25 }
                },

                Header = new HeaderConfig
                {
                    Height = 80,
                    ShowDivider = true,
                    Left = new HeaderSection
                    {
                        Elements = new List<ContentElement>
                        {
                            new ContentElement
                            {
                                Type = ReportContentType.Image,
                                ImageConfig = new ImageConfig
                                {
                                    Source = @"C:/logo/customer.jpg",
                                    WidthCm = 4,
                                    HeightCm = 2,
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
                                    Source = @"C:/logo/PT logo.jpg",
                                    WidthCm = 4,
                                    HeightCm = 2,
                                    Alignment = ReportImageAlignment.Right
                                }
                            }
                        }
                    }
                },

                Footer = new FooterConfig
                {
                    Height = 40,
                    ShowPageNumbers = true,
                    AdditionalElements = new List<ContentElement>
                    {
                        new ContentElement
                        {
                            Type = ReportContentType.Text,
                            TextConfig = new TextConfig
                            {
                                Content = "生成时间：{{GeneratedTime}}",
                                Alignment = ReportTextAlignment.Right
                            }
                        }
                    }
                },

                ContentSections = new List<ContentSection>
                {
                    new ContentSection
                    {
                        Type = ReportContentType.Text,
                        TextConfig = new TextConfig
                        {
                            Content = "MonthReport",
                            FontSize = 18,
                            FontWeight = ReportFontWeight.Bold,
                            Alignment = ReportTextAlignment.Center
                        }
                    },
                    new ContentSection
                    {
                        Type = ReportContentType.Table,
                        TableConfig = new TableConfig
                        {
                            Columns = Enumerable.Range(1,10).Select(i=> new TableColumn
                            {
                                Key = $"col{i}", Title = $"列{i}", Width = 70
                            }).ToList(),
                            RepeatHeaderOnNewPage = true
                        }
                    },
                    new ContentSection { Type = ReportContentType.Chart, ChartConfig = new ChartConfig { Type = ReportChartType.Line, Title = "折线图" } },
                    new ContentSection { Type = ReportContentType.Chart, ChartConfig = new ChartConfig { Type = ReportChartType.Area, Title = "曲面图" } },
                    new ContentSection { Type = ReportContentType.Chart, ChartConfig = new ChartConfig { Type = ReportChartType.Pie, Title = "饼状图" } },
                    new ContentSection { Type = ReportContentType.Chart, ChartConfig = new ChartConfig { Type = ReportChartType.Bar, Title = "柱状图" } },
                    new ContentSection { Type = ReportContentType.Chart, ChartConfig = new ChartConfig { Type = ReportChartType.Radar, Title = "雷达图" } },
                    new ContentSection { Type = ReportContentType.Image, ImageConfig = new ImageConfig { Source = @"C:/logo/test.png", WidthCm = 12, HeightCm = 8 } },
                    new ContentSection { Type = ReportContentType.Text, TextConfig = new TextConfig { Content = "asdffggghhh", Alignment = ReportTextAlignment.Center } }
                }
            };

            await manager.SaveTemplateAsync("MonthReport", template);
            Console.WriteLine("✅ MonthReport 模板创建完成");
        }

        private static ReportData BuildTestReportData()
        {
            var data = new ReportData
            {
                TemplateName = "MonthReport",
                Title = "MonthReport",
                GeneratedTime = DateTime.Now
            };

            var ds = new ReportDataSource();

            ds.Items.Add(new ReportContentItem { Type = ReportContentType.Text, Text = new TextData { Content = "MonthReport" } });
            ds.Items.Add(BuildTestTable());
            ds.Items.Add(BuildLineChart());
            ds.Items.Add(BuildAreaChart());
            ds.Items.Add(BuildPieChart());
            ds.Items.Add(BuildBarChart());
            ds.Items.Add(BuildRadarChart());

            ds.Items.Add(new ReportContentItem
            {
                Type = ReportContentType.Image,
                Image = new ImageData { ImagePath = @"C:/Users/Administrator/DCS_WebHMI/date/images/zk.jpg", WidthCm = 12, HeightCm = 8 }
            });

            ds.Items.Add(new ReportContentItem
            {
                Type = ReportContentType.Text,
                Text = new TextData { Content = "asdffggghhh" }
            });

            data.DataSource = ds;
            return data;
        }

        private static ReportContentItem BuildTestTable()
        {
            var table = new TableData
            {
                Columns = Enumerable.Range(1, 10).Select(i => new TableColumn
                {
                    Key = $"col{i}",
                    Title = $"列{i}",
                    Width = 10
                }).ToList()
            };

            for (int i = 1; i <= 20; i++)
            {
                var row = new Dictionary<string, object>();
                for (int c = 1; c <= 10; c++)
                    row[$"col{c}"] = $"数据{i}-{c}";
                table.Rows.Add(row);
            }

            return new ReportContentItem { Type = ReportContentType.Table, Table = table };
        }

        private static ReportContentItem BuildLineChart() => new()
        {
            Type = ReportContentType.Chart,
            Chart = new ChartData
            {
                Type = ReportChartType.Line,
                Labels = new List<string> { "1月", "2月", "3月", "4月" },
                Series = new() { ["温度"] = new() { 10, 20, 15, 25 } }
            }
        };

        private static ReportContentItem BuildAreaChart() => new()
        {
            Type = ReportContentType.Chart,
            Chart = new ChartData
            {
                Type = ReportChartType.Area,
                Labels = new List<string> { "周1", "周2", "周3" },
                Series = new() { ["产量"] = new() { 50, 80, 70 } }
            }
        };

        private static ReportContentItem BuildPieChart() => new()
        {
            Type = ReportContentType.Chart,
            Chart = new ChartData
            {
                Type = ReportChartType.Pie,
                Labels = new List<string> { "A", "B", "C" },
                Series = new() { ["占比"] = new() { 30, 50, 20 } }
            }
        };

        private static ReportContentItem BuildBarChart() => new()
        {
            Type = ReportContentType.Chart,
            Chart = new ChartData
            {
                Type = ReportChartType.Bar,
                Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
                Series = new() { ["销量"] = new() { 100, 150, 120, 180 } }
            }
        };

        private static ReportContentItem BuildRadarChart() => new()
        {
            Type = ReportContentType.Chart,
            Chart = new ChartData
            {
                Type = ReportChartType.Radar,
                Labels = new List<string> { "指标1", "指标2", "指标3", "指标4" },
                Series = new() { ["评分"] = new() { 80, 90, 75, 85 } }
            }
        };
    }
}