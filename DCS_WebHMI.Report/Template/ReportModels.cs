using System;
using System.Collections.Generic;
using System.Drawing;

//namespace DCS_WebHMI.Report.Models;





namespace DCS_WebHMI.Report.Models;

/// <summary>
/// 报表总数据源（包含多段内容：文字、表格、图表、图片）
/// </summary>
public class ReportDataSource
{
    /// <summary>
    /// 所有要渲染到PDF正文的内容段（顺序渲染）
    /// </summary>
    public List<ReportContentItem> Items { get; set; } = new();
}

/// <summary>
/// 单段内容（文字/表格/图表/图片）
/// </summary>
public class ReportContentItem
{
    /// <summary>
    /// 内容类型
    /// </summary>
    public ReportContentType Type { get; set; }

    /// <summary>
    /// 文字数据
    /// </summary>
    public TextData? Text { get; set; }

    /// <summary>
    /// 表格数据
    /// </summary>
    public TableData? Table { get; set; }

    /// <summary>
    /// 图表数据
    /// </summary>
    public ChartData? Chart { get; set; }

    /// <summary>
    /// 图片数据
    /// </summary>
    public ImageData? Image { get; set; }
}

/// <summary>
/// 文字数据
/// </summary>
public class TextData
{
    public string Content { get; set; } = string.Empty;
    public double FontSize { get; set; } = 12;
    public ReportTextAlignment Alignment { get; set; } = ReportTextAlignment.Left;
}

/// <summary>
/// 表格数据
/// </summary>
public class TableData
{
    /// <summary>
    /// 列名 + 键
    /// </summary>
    public List<TableColumn> Columns { get; set; } = new();

    /// <summary>
    /// 行数据
    /// </strong>
    public List<Dictionary<string, object>> Rows { get; set; } = new();
}

/// <summary>
/// 图表数据
/// </summary>
public class ChartData
{
    public ReportChartType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<string> Labels { get; set; } = new();
    public Dictionary<string, List<double>> Series { get; set; } = new();
    public double WidthCm { get; set; } = 16;
    public double HeightCm { get; set; } = 10;
}

/// <summary>
/// 图片数据
/// </summary>
public class ImageData
{
    public string ImagePath { get; set; } = string.Empty;
    public double WidthCm { get; set; } = 12;
    public double HeightCm { get; set; } = 8;
    public ReportImageAlignment Alignment { get; set; } = ReportImageAlignment.Center;
}







/// <summary>
/// 报表数据容器
/// </summary>
public class ReportData
{
    public string ReportId { get; set; } = Guid.NewGuid().ToString();
    public string TemplateName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime GeneratedTime { get; set; } = DateTime.Now;
    public Dictionary<string, object> Parameters { get; set; } = new();
    // public object DataSource { get; set; } = new();
    public ReportDataSource DataSource { get; set; } = new();
    public void SetDataSource(object dataSource)
    {
        if (dataSource is ReportDataSource ds)
        {
            DataSource = ds;
        }
        else
        {
            // 如果不是标准结构，至少不报错
            DataSource = new ReportDataSource();
        }
    }
}

/// <summary>
/// 报表配置
/// </summary>
public class ReportConfiguration
{
    public PageConfig Page { get; set; } = new();
    public HeaderConfig Header { get; set; } = new();
    public FooterConfig Footer { get; set; } = new();
    public List<ContentSection> ContentSections { get; set; } = new();
}

/// <summary>
/// 页面配置
/// </summary>
public class PageConfig
{
    public ReportPageSize Size { get; set; } = ReportPageSize.A4;  // 修改：使用新的枚举名
    public Margins Margins { get; set; } = new();
    public ReportOrientation Orientation { get; set; } = ReportOrientation.Portrait;  // 修改：使用新的枚举名
}

/// <summary>
/// 页眉配置
/// </summary>
public class HeaderConfig
{
    public double Height { get; set; } = 80;
    public HeaderSection Left { get; set; } = new();
    public HeaderSection Center { get; set; } = new();
    public HeaderSection Right { get; set; } = new();
    public bool ShowDivider { get; set; } = true;
    public Color DividerColor { get; set; } = Color.Gray;
    public double DividerThickness { get; set; } = 1;
}

/// <summary>
/// 页眉区域
/// </summary>
public class HeaderSection
{
    public List<ContentElement> Elements { get; set; } = new();
}

/// <summary>
/// 页脚配置
/// </summary>
public class FooterConfig
{
    public double Height { get; set; } = 50;
    public bool ShowPageNumbers { get; set; } = true;
    public string PageNumberFormat { get; set; } = "第 {current} 页 / 共 {total} 页";
    public bool ShowDivider { get; set; } = true;
    public Color DividerColor { get; set; } = Color.Gray;
    public double DividerThickness { get; set; } = 1;
    public List<ContentElement> AdditionalElements { get; set; } = new();
}

/// <summary>
/// 内容区域
/// </summary>
public class ContentSection
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public ReportContentType Type { get; set; }  // 修改：使用新的枚举名
    public object Data { get; set; } = new();
    public TextConfig? TextConfig { get; set; }
    public TableConfig? TableConfig { get; set; }
    public ChartConfig? ChartConfig { get; set; }
    public ImageConfig? ImageConfig { get; set; }
}

/// <summary>
/// 文本配置
/// </summary>
public class TextConfig
{
    public string Content { get; set; } = string.Empty;
    public string FontFamily { get; set; } = "Arial";
    public double FontSize { get; set; } = 12;
    public ReportFontWeight FontWeight { get; set; } = ReportFontWeight.Normal;  // 修改
    public ReportTextAlignment Alignment { get; set; } = ReportTextAlignment.Left;  // 修改
    public Color Color { get; set; } = Color.Black;
    public double? LineHeight { get; set; }
    public bool IsHyperlink { get; set; }
    public string? HyperlinkUrl { get; set; }
}

/// <summary>
/// 表格配置
/// </summary>
public class TableConfig
{
    public List<TableColumn> Columns { get; set; } = new();
    public List<Dictionary<string, object>> Rows { get; set; } = new();
    public TableStyle Style { get; set; } = new();
    public bool RepeatHeaderOnNewPage { get; set; } = true;
    public double? HeaderHeight { get; set; }
    public double? RowHeight { get; set; }
}

/// <summary>
/// 表格列定义
/// </summary>
public class TableColumn
{
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public double Width { get; set; } = 100;
    public ReportTextAlignment Alignment { get; set; } = ReportTextAlignment.Left;  // 修改
    public string? Format { get; set; }
}

/// <summary>
/// 表格样式
/// </summary>
public class TableStyle
{
    public Color HeaderBackgroundColor { get; set; } = Color.LightGray;
    public Color AlternateRowColor { get; set; } = Color.WhiteSmoke;
    public Color BorderColor { get; set; } = Color.Black;
    public double BorderThickness { get; set; } = 0.5;
    public ReportFontWeight HeaderFontWeight { get; set; } = ReportFontWeight.Bold;  // 修改
    public double HeaderFontSize { get; set; } = 11;
    public double CellFontSize { get; set; } = 10;
    public double CellPadding { get; set; } = 5;
}

/// <summary>
/// 图表配置
/// </summary>
public class ChartConfig
{
    public ReportChartType Type { get; set; } = ReportChartType.Bar;  // 修改
    public string Title { get; set; } = string.Empty;
    public List<string> Labels { get; set; } = new();
    //public List<ChartDataset> Datasets { get; set; } = new();
    public double WidthCm { get; set; } = 16;
    public double HeightCm { get; set; } = 10;
    public bool ShowLegend { get; set; } = true;
    public Dictionary<string, List<double>> Series { get; set; } = new(); // 多序列
}

/// <summary>
/// 图表数据集
/// </summary>
//public class ChartDataset
//{
//    public string Label { get; set; } = string.Empty;
//    public List<double> Data { get; set; } = new();
//    public string Color { get; set; } = "#4A90E2";
//}

//public class ChartConfig
//{
//    public ChartType Type { get; set; }
//    public string Title { get; set; }
//    public List<string> Labels { get; set; } = new();
//    public Dictionary<string, List<double>> Series { get; set; } = new(); // 多序列
//    public double WidthCm { get; set; } = 16;
//    public double HeightCm { get; set; } = 10;
//}

/// <summary>
/// 图片配置
/// </summary>
public class ImageConfig
{
    public string ImagePath { get; set; }
    public string Source { get; set; } = string.Empty;
    public double WidthCm { get; set; }
    public double HeightCm { get; set; }
    public bool MaintainAspectRatio { get; set; } = true;
    public ReportImageAlignment Alignment { get; set; } = ReportImageAlignment.Center;  // 修改
}

// ========== 重命名的枚举，避免与 QuestPDF 冲突 ==========

/// <summary>
/// 报表页面大小
/// </summary>
public enum ReportPageSize
{
    A4,
    Letter,
    Legal,
    A3,
    A5
}

/// <summary>
/// 报表方向
/// </summary>
public enum ReportOrientation
{
    Portrait,
    Landscape
}

/// <summary>
/// 报表内容类型
/// </summary>
public enum ReportContentType
{
    Text=0,
    Table=1,
    Chart=2,
    Image=3
}

/// <summary>
/// 字体粗细
/// </summary>
public enum ReportFontWeight
{
    Normal,
    Bold,
    Italic,
    BoldItalic
}

/// <summary>
/// 文本对齐方式
/// </summary>
public enum ReportTextAlignment
{
    Left,
    Center,
    Right,
    Justify
}

/// <summary>
/// 图表类型
/// </summary>
public enum ReportChartType
{
    Line,       // 曲线图
    Bar,     // 柱状图
    Pie,        // 饼状图
    Area,       // 曲面图
    Doughnut,   // 环形图
    Radar       // 雷达图
}

/// <summary>
/// 图片对齐方式
/// </summary>
public enum ReportImageAlignment
{
    Left,
    Center,
    Right,
    Stretch
}

// 保留原有的 Margins 类（没有冲突）
public class Margins
{
    public double Top { get; set; } = 40;
    public double Bottom { get; set; } = 40;
    public double Left { get; set; } = 40;
    public double Right { get; set; } = 40;
}
/// <summary>
/// 内容元素（用于页眉页脚）
/// </summary>
public class ContentElement
{
    public ReportContentType Type { get; set; }
    public TextConfig? TextConfig { get; set; }
    public TableConfig? TableConfig { get; set; }
    public ChartConfig? ChartConfig { get; set; }
    public ImageConfig? ImageConfig { get; set; }
}