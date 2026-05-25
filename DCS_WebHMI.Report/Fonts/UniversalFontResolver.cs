


//using System;
//using System.IO;
//using PdfSharp.Fonts;

//namespace DCS_WebHMI.Report
//{
//    public class UniversalFontResolver : IFontResolver
//    {
//        public UniversalFontResolver()
//        {
//            Console.WriteLine("==================================================");
//            Console.WriteLine("✅ 绝对不崩溃版 - 只使用系统 TTF 字体");
//            Console.WriteLine("==================================================");
//        }

//        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
//        {
//            Console.WriteLine($"\n🔍 解析字体: {familyName}");

//            // 全部强制使用 Arial 系统 TTF 字体
//            return new FontResolverInfo("Arial");
//        }

//        public byte[] GetFont(string faceName)
//        {
//            try
//            {
//                // 唯一方案：只使用系统自带的 ARIAL.TTF（纯 TTF，永不崩溃）
//                string arialPath = Path.Combine(
//                    Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
//                    "arial.ttf"
//                );

//                Console.WriteLine($"✅ 加载系统字体: arial.ttf");
//                byte[] bytes = File.ReadAllBytes(arialPath);
//                Console.WriteLine($"✅ 字体加载成功，大小: {bytes.Length} 字节");

//                return bytes;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"❌ 致命错误: {ex}");
//                throw;
//            }
//        }
//    }
//}

using System;
using System.IO;
using PdfSharp.Fonts;
using PdfSharp.Drawing;

namespace DCS_WebHMI.Report
{
    public class UniversalFontResolver : IFontResolver
    {
        public UniversalFontResolver()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("✅ 终极完美版：黑体 simhei.ttf (TTF) → 不崩溃 + 中文正常");
            Console.WriteLine("==================================================");
        }

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            Console.WriteLine($"\n🔍 解析字体: {familyName}");

            // 必须满足 MigraDoc 强制要求
            if (familyName.Equals("Courier New", StringComparison.OrdinalIgnoreCase))
            {
                return new FontResolverInfo("CourierNew");
            }

            // 全部使用 黑体（TTF格式，永不崩溃）
            return new FontResolverInfo("SimHei");
        }

        public byte[] GetFont(string faceName)
        {
            try
            {
                // 1. MigraDoc 必须的 Courier New
                if (faceName == "CourierNew")
                {
                    var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "cour.ttf");
                    Console.WriteLine("✅ 加载 Courier New");
                    return File.ReadAllBytes(path);
                }

                // ==========================
                // 核心：加载 黑体 simhei.ttf
                // 这是 TTF 字体！PDFsharp 100% 支持！
                // ==========================
                var fontPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                    "simhei.ttf"
                );

                Console.WriteLine($"✅ 加载黑体 (TTF): {fontPath}");
                return File.ReadAllBytes(fontPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 字体加载失败: {ex.Message}");
                throw;
            }
        }
    }
}