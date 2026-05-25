using AutoMapper.Execution;
using DCS_WebHMI.Report.Fonts;
using DCS_WebHMI.Report.Models;
using DCS_WebHMI.Report.Template;
using Microsoft.Extensions.Logging;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot.SkiaSharp;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MUnit = MigraDoc.DocumentObjectModel.Unit;

namespace DCS_WebHMI.Report;
public interface IPdfReportGenerator
{
    Task<byte[]> GenerateAsync(ReportData data);
}

public partial class MigraDocPdfReportGenerator : IPdfReportGenerator
{
    private readonly IReportTemplateManager _templateManager;
    private readonly ILogger<MigraDocPdfReportGenerator> _logger;

    public MigraDocPdfReportGenerator(IReportTemplateManager templateManager, ILogger<MigraDocPdfReportGenerator> logger)
    {
        _templateManager = templateManager;
        _logger = logger;
    }

    public async Task<byte[]> GenerateAsync(ReportData data)
    {
        try
        {
            var template = await _templateManager.GetTemplateAsync(data.TemplateName);

            var document = new Document();
            var section = document.AddSection();

            document.Styles.Normal.Font.Name = "SimSun";
            document.Styles.Normal.Font.Size = 10;

            SetupPage(section, template.Page);
            BuildHeader(section, template.Header, data);


            //BuildContent(section, data.DataSource);
            BuildFooter(section, template.Footer, data);
            BuildContent(section, template, data);
            var renderer = new PdfDocumentRenderer();
            _logger.LogInformation("数据准备完成，准备生成PDF");
           try  
            {
                renderer.Document = document;
                renderer.RenderDocument();
            }
           catch (NullReferenceException ex)
            {
                // 打印完整调用栈
                Console.WriteLine($"❌ RenderDocument 崩溃！完整调用栈：{ex.ToString()}");
                throw;
            }

        using var ms = new MemoryStream();
            renderer.PdfDocument.Save(ms);
            return ms.ToArray();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PDF生成失败");
            throw;
        }
    }

    private void SetupPage(Section section, PageConfig page)
    {
        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.Orientation = page.Orientation == ReportOrientation.Landscape
            ? Orientation.Landscape
            : Orientation.Portrait;
        if (section.PageSetup.Orientation == Orientation.Portrait)
        {
            // 竖版 A4
            section.PageSetup.PageWidth = MUnit.FromMillimeter(210);
            section.PageSetup.PageHeight = MUnit.FromMillimeter(297);
        }
        else
        {
            // 横版 A4
            section.PageSetup.PageWidth = MUnit.FromMillimeter(297);
            section.PageSetup.PageHeight = MUnit.FromMillimeter(210);
        }

        section.PageSetup.LeftMargin = MUnit.FromMillimeter(page.Margins.Left);
        section.PageSetup.RightMargin = MUnit.FromMillimeter(page.Margins.Right);
        section.PageSetup.TopMargin = MUnit.FromMillimeter(page.Margins.Top);
        section.PageSetup.BottomMargin = MUnit.FromMillimeter(page.Margins.Bottom);
        //section.PageSetup.TopMargin = MUnit.FromMillimeter(page.Margins.Top);
    }

    private MigraDoc.DocumentObjectModel.Color ToXColor(System.Drawing.Color color)
    {
        return MigraDoc.DocumentObjectModel.Color.FromArgb(
            color.A,
            color.R,
            color.G,
            color.B);
    }
    private void BuildHeader(Section section, HeaderConfig header, ReportData data)
    {
        var headerSection = section.Headers.Primary;

        // 1. 创建页眉表格，设置高度和边距
        var table = new Table();
        table.AddColumn(MUnit.FromCentimeter(4));
        table.AddColumn(MUnit.FromCentimeter(8));
        table.AddColumn(MUnit.FromCentimeter(4));

        var row = table.AddRow();
        // ✅ 强制设置页眉行高度，和模板保持一致
        row.Height = MUnit.FromMillimeter(header.Height);
        // ✅ 关键：取消表格的上下默认边距，消除内部空白
        table.Format.SpaceBefore = 0;
        table.Format.SpaceAfter = 0;

        FillElement(row.Cells[0], header.Left.Elements, data, ParagraphAlignment.Left);
        FillElement(row.Cells[1], header.Center.Elements, data, ParagraphAlignment.Center);
        FillElement(row.Cells[2], header.Right.Elements, data, ParagraphAlignment.Right);

        headerSection.Add(table);

        // 2. 分割线（保留，和正文之间留一点间距）
        if (header.ShowDivider)
        {
            double leftMargin = section.PageSetup.LeftMargin.Millimeter;
            double rightMargin = section.PageSetup.RightMargin.Millimeter;
            double lineWidth = 210 - leftMargin - rightMargin;

            var lineTable = new Table();
            lineTable.AddColumn(MUnit.FromMillimeter(lineWidth));
            lineTable.Format.SpaceBefore = MUnit.FromMillimeter(1); // 分割线前留 1mm，不挤在一起
            lineTable.Format.SpaceAfter = 0;

            var lineRow = lineTable.AddRow();
            lineRow.Height = MUnit.FromMillimeter(0.1);
            lineRow.Cells[0].Borders.Bottom.Visible = true;
            lineRow.Cells[0].Borders.Bottom.Color = ToXColor(header.DividerColor);
            lineRow.Cells[0].Borders.Bottom.Width = MUnit.FromMillimeter(header.DividerThickness);

            headerSection.Add(lineTable);
        }
    }

    private void BuildFooter(Section section, FooterConfig footer, ReportData data)
    {
        var f = section.Footers.Primary;

        // =============================
        // ✅ 页脚分割线（铺满整行）
        // =============================
        if (footer.ShowDivider)
        {
            // ✅ 全部转成 毫米 计算
            var pageWidthMm = section.PageSetup.PageWidth.Millimeter;
            var leftMm = section.PageSetup.LeftMargin.Millimeter;
            var rightMm = section.PageSetup.RightMargin.Millimeter;
            var availableWidthMm = pageWidthMm - leftMm - rightMm;

            var lineTable = new Table();
            lineTable.AddColumn(MUnit.FromMillimeter(availableWidthMm));
            lineTable.Format.LeftIndent = 0;
            lineTable.Format.RightIndent = 0;

            var lineRow = lineTable.AddRow();
            lineRow.Height = MUnit.FromMillimeter(0.1);
            lineRow.Cells[0].Borders.Top.Visible = true;
            lineRow.Cells[0].Borders.Top.Color = ToXColor(footer.DividerColor);
            lineRow.Cells[0].Borders.Top.Width = MUnit.FromMillimeter(footer.DividerThickness);

            lineTable.Format.SpaceAfter = MUnit.FromMillimeter(3);
            f.Add(lineTable);
        }

        if (footer.ShowPageNumbers)
        {
            var p = f.AddParagraph();
            p.Format.Alignment = ParagraphAlignment.Center;
            p.AddText("第 ");
            p.AddPageField();
            p.AddText(" 页 / 共 ");
            p.AddNumPagesField();
            p.AddText(" 页");
        }

        foreach (var el in footer.AdditionalElements)
        {
            if (el.Type == ReportContentType.Text && el.TextConfig != null)
            {
                var p = f.AddParagraph(Replace(el.TextConfig.Content, data));
                p.Format.Alignment = ParagraphAlignment.Right;
            }
        }
    }

    // ==============================================
    // ✅【核心修复】完整重写：按【模板结构】渲染
    // ==============================================
    private void BuildContent(Section section, ReportConfiguration template, ReportData data)
    {
        var dataItems = data.DataSource.Items.ToList();

        // 遍历【模板定义的内容顺序】，而不是直接遍历数据
        foreach (var sectionConfig in template.ContentSections)
        {
            // 找到【对应类型】的第一个数据项（按顺序匹配）
            var dataItem = dataItems.FirstOrDefault(x => x.Type == sectionConfig.Type);
            if (dataItem == null)
                continue;

            // 按模板配置 + 数据 一起渲染
            switch (dataItem.Type)
            {
                case ReportContentType.Text:
                    if (dataItem.Text != null)
                        RenderTextByTemplate(section, sectionConfig.TextConfig, dataItem.Text);
                    break;

                case ReportContentType.Table:
                    if (dataItem.Table != null)
                        RenderTableByTemplate(section, sectionConfig.TableConfig, dataItem.Table);
                    break;

                case ReportContentType.Chart:
                    if (dataItem.Chart != null)
                        RenderChartSafe(section, dataItem.Chart);
                    break;

                case ReportContentType.Image:
                    if (dataItem.Image != null)
                        RenderImageByTemplate(section, sectionConfig.ImageConfig, dataItem.Image);
                    break;
            }
        }
    }
    //private void BuildContent(Section section, ReportDataSource dataSource)
    //{
    //    foreach (var item in dataSource.Items)
    //    {
    //        switch (item.Type)
    //        {
    //            case ReportContentType.Text:
    //                if (item.Text != null)
    //                    RenderText(section, item.Text);
    //                break;

    //            case ReportContentType.Table:
    //                if (item.Table != null)
    //                    RenderTable(section, item.Table);
    //                break;

    //            case ReportContentType.Chart:
    //                if (item.Chart != null)
    //                    RenderChartSafe(section, item.Chart);
    //                break;

    //            case ReportContentType.Image:
    //                if (item.Image != null)
    //                    RenderImage(section, item.Image);
    //                break;
    //        }
    //    }
    //}


    // ==============================================
    // ✅ 模板驱动的文本渲染
    // ==============================================
    private void RenderTextByTemplate(Section section, TextConfig config, TextData data)
    {
        var p = section.AddParagraph(Replace(data.Content, null));
        p.Format.Font.Size = MUnit.FromPoint(config.FontSize);
        p.Format.Font.Bold = config.FontWeight == ReportFontWeight.Bold;

        p.Format.Alignment = config.Alignment switch
        {
            ReportTextAlignment.Center => ParagraphAlignment.Center,
            ReportTextAlignment.Right => ParagraphAlignment.Right,
            _ => ParagraphAlignment.Left
        };
    }

    // ==============================================
    // ✅ 模板驱动的表格渲染（列宽/标题 来自模板）
    // ==============================================
    private void RenderTableByTemplate(Section section, TableConfig config, TableData data)
    {
        var table = section.AddTable();
        foreach (var col in config.Columns)
            table.AddColumn(MUnit.FromMillimeter(col.Width));

        var header = table.AddRow();
        for (int i = 0; i < config.Columns.Count; i++)
        {
            header.Cells[i].AddParagraph(config.Columns[i].Title);
            header.Cells[i].Format.Font.Bold = true;
        }

        foreach (var row in data.Rows)
        {
            var r = table.AddRow();
            for (int i = 0; i < config.Columns.Count; i++)
            {
                var key = config.Columns[i].Key;
                var val = row.TryGetValue(key, out var v) ? v?.ToString() ?? "" : "";
                r.Cells[i].AddParagraph(val);
            }
        }
    }

    // ==============================================
    // ✅ 模板驱动的图片渲染
    // ==============================================
    private void RenderImageByTemplate(Section section, ImageConfig config, ImageData data)
    {
        try
        {
            if (!File.Exists(data.ImagePath)) return;
            var paragraph = section.AddParagraph();
            paragraph.Format.Alignment = config.Alignment switch
            {
                ReportImageAlignment.Left => ParagraphAlignment.Left,
                ReportImageAlignment.Right => ParagraphAlignment.Right,
                _ => ParagraphAlignment.Center
            };
            var image = paragraph.AddImage(data.ImagePath);
            image.Width = MUnit.FromCentimeter(config.WidthCm);
            image.Height = MUnit.FromCentimeter(config.HeightCm);
        }
        catch { }
    }





    //private void RenderText(Section section, TextData data)
    //{
    //    var p = section.AddParagraph(data.Content);
    //    p.Format.Font.Size = MUnit.FromPoint(data.FontSize);
    //    p.Format.Alignment = data.Alignment switch
    //    {
    //        ReportTextAlignment.Center => ParagraphAlignment.Center,
    //        ReportTextAlignment.Right => ParagraphAlignment.Right,
    //        _ => ParagraphAlignment.Left
    //    };
    //}

    //private void RenderTable(Section section, TableData data)
    //{
    //    var table = section.AddTable();
    //    foreach (var col in data.Columns)
    //        table.AddColumn(MUnit.FromMillimeter(col.Width));

    //    var header = table.AddRow();
    //    for (int i = 0; i < data.Columns.Count; i++)
    //    {
    //        header.Cells[i].AddParagraph(data.Columns[i].Title);
    //        header.Cells[i].Format.Font.Bold = true;
    //    }

    //    foreach (var row in data.Rows)
    //    {
    //        var r = table.AddRow();
    //        for (int i = 0; i < data.Columns.Count; i++)
    //        {
    //            var key = data.Columns[i].Key;
    //            var val = row.TryGetValue(key, out var v) ? v?.ToString() ?? "" : "";
    //            r.Cells[i].AddParagraph(val);
    //        }
    //    }
    //}

    private void RenderChartSafe(Section section, ChartData config)
    {
        try
        {
            var plot = new PlotModel { Title = config.Title };

            if (config.Type == ReportChartType.Pie || config.Type == ReportChartType.Doughnut)
            {
                var pie = new PieSeries();
                var data = config.Series.Values.FirstOrDefault()?.ToList() ?? new List<double>();
                for (int i = 0; i < config.Labels.Count && i < data.Count; i++)
                    pie.Slices.Add(new PieSlice(config.Labels[i], data[i]));
                plot.Series.Add(pie);
            }
            else
            {
                plot.Axes.Add(new CategoryAxis { Position = AxisPosition.Bottom });
                plot.Axes.Add(new LinearAxis { Position = AxisPosition.Left });

                foreach (var ser in config.Series)
                {
                    var line = new LineSeries { Title = ser.Key };
                    for (int i = 0; i < ser.Value.Count; i++)
                        line.Points.Add(new DataPoint(i, ser.Value[i]));
                    plot.Series.Add(line);
                }
            }

            string tempPng = Path.ChangeExtension(Path.GetTempFileName(), ".png");
            var exporter = new PngExporter();
            exporter.Width = 800;
            exporter.Height = 480;
            using (var stream = File.Create(tempPng))
            {
                exporter.Export(plot, stream);
            }

            var para = section.AddParagraph();
            para.Format.Alignment = ParagraphAlignment.Center;
            var img = para.AddImage(tempPng);
            img.Width = MUnit.FromCentimeter(config.WidthCm);
            img.Height = MUnit.FromCentimeter(config.HeightCm);

            File.Delete(tempPng);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "图表生成失败");
        }
    }

    //private void RenderImage(Section section, ImageData config)
    //{
    //    try
    //    {
    //        if (!File.Exists(config.ImagePath)) return;
    //        var paragraph = section.AddParagraph();
    //        paragraph.Format.Alignment = config.Alignment switch
    //        {
    //            ReportImageAlignment.Left => ParagraphAlignment.Left,
    //            ReportImageAlignment.Right => ParagraphAlignment.Right,
    //            _ => ParagraphAlignment.Center
    //        };
    //        var image = paragraph.AddImage(config.ImagePath);
    //        image.Width = MUnit.FromCentimeter(config.WidthCm);
    //        image.Height = MUnit.FromCentimeter(config.HeightCm);
    //    }
    //    catch { }
    //}

    private void FillElement(Cell cell, List<ContentElement> elements, ReportData data, ParagraphAlignment align)
    {
        cell.Format.Alignment = align;

        foreach (var el in elements)
        {
            if (el.Type == ReportContentType.Text && el.TextConfig != null)
            {
                var p = cell.AddParagraph(Replace(el.TextConfig.Content, data));
                p.Format.Font.Size = MUnit.FromPoint(el.TextConfig.FontSize);
                p.Format.Alignment = align;
                // ✅ 取消段落的上下边距，让文字紧贴单元格
                p.Format.SpaceBefore = 0;
                p.Format.SpaceAfter = 0;
            }

            if (el.Type == ReportContentType.Image && el.ImageConfig != null)
            {
                try
                {
                    string imagePath = el.ImageConfig.Source;
                    if (!File.Exists(imagePath))
                    {
                        _logger.LogWarning($"页眉图片不存在：{imagePath}");
                        continue;
                    }

                    var p = cell.AddParagraph();
                    p.Format.Alignment = align;
                    // ✅ 取消图片段落的上下边距，消除图片周围空白
                    p.Format.SpaceBefore = 0;
                    p.Format.SpaceAfter = 0;

                    var img = p.AddImage(imagePath);
                    img.Width = MUnit.FromCentimeter(el.ImageConfig.WidthCm);
                    img.Height = MUnit.FromCentimeter(el.ImageConfig.HeightCm);
                }
                catch { }
            }
        }
    }

    private string Replace(string text, ReportData data)
    {
        if (string.IsNullOrEmpty(text)) return text;
        //text = text.Replace("{{GeneratedTime}}", data.GeneratedTime.ToString("yyyy-MM-dd HH:mm:ss"));
        //text = text.Replace("{{Title}}", data.Title);
        //text = text.Replace("{{ReportId}}", data.ReportId);

        text = text.Replace("{{GeneratedTime}}", data?.GeneratedTime.ToString("yyyy-MM-dd HH:mm:ss") ?? "");
        text = text.Replace("{{Title}}", data?.Title ?? "");
        text = text.Replace("{{ReportId}}", data?.ReportId ?? "");

        foreach (var p in data?.Parameters ?? Enumerable.Empty<KeyValuePair<string, object>>())
        {
            text = text.Replace($"{{{{{p.Key}}}}}", p.Value?.ToString() ?? "");
        }

        return text;
    }
}

// 字体修复类（解决 Courier New 报错）
public class CustomFontResolver : IFontResolver
{
    public byte[] GetFont(string faceName)
    {
        return null;
    }

    public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        return new FontResolverInfo("SimSun");
    }
}