using System.Collections.Generic;

namespace DCS_WebHMI.Report.Fonts;

public class PdfFontResolverOptions
{
    /// <summary>字体名称 -> 嵌入资源路径的映射</summary>
    public Dictionary<string, string> FontMappings { get; set; } = new();

    /// <summary>后备字体名称（当请求的字体无法解析时使用）</summary>
    public string FallbackFontName { get; set; } = "微软雅黑";

    /// <summary>是否在 Windows 环境下回退到系统字体（简单但不跨平台）</summary>
    public bool UseWindowsFontsUnderWindows { get; set; } = false;
}