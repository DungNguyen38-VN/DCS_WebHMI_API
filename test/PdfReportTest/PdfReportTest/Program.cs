using DCS_WebHMI.Test;
using System;
using System.Text;
using System.Threading.Tasks;

namespace DCS_WebHMI
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // 🔥 英文版 Windows + .NET 5+ 控制台中文不乱码 终极修复
            try
            {
                // 1. 强制控制台使用 UTF-8
                Console.OutputEncoding = Encoding.UTF8;
                Console.InputEncoding = Encoding.UTF8;

                // 2. 可选：强制设置控制台代码页（仅 Windows 有效）
                if (OperatingSystem.IsWindows())
                {
                    var psi = new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c chcp 65001 > nul")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                    using var p = System.Diagnostics.Process.Start(psi);
                    p.WaitForExit();
                }
            }
            catch
            {
                // 异常也不影响主程序，只是控制台可能还是乱码，但不崩溃
            }

            // 你的测试代码
            await PdfReportTest.RunFullPdfGenerationTest();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}