using Abp;
using Abp.Dependency;
using Castle.Core.Logging;
using log4net.Repository.Hierarchy;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebHMI.API.Charts.ImageConverters
{
    public class BrowserImageConverter : IAsyncDisposable, IImageConverter
    {
        private readonly ILogger _logger;

        private IBrowser _browser;
        private IPlaywright _playwright;

        private BrowserImageConverter()
        {
            _logger = IocManager.Instance.Resolve<Castle.Core.Logging.ILoggerFactory>().Create(GetType());
            _logger.Info($"Creating {nameof(BrowserImageConverter)}...");
        }

        public static async Task<BrowserImageConverter> CreateAsync(string converterBrowser)
        {
            // Consider check whether everything is installed https://playwright.dev/dotnet/docs/browsers

            var converter = new BrowserImageConverter();

            converter._playwright = await Playwright.CreateAsync();
            var browserOptions = new BrowserTypeLaunchOptions { Channel = converterBrowser };
            converter._browser = await converter._playwright.Chromium.LaunchAsync(browserOptions);

            return converter;
        }

        public async Task<byte[]> ConvertSvgToPngAsync(string svgchart)
        {
            var page = await _browser.NewPageAsync();
            await page.SetContentAsync(svgchart);

            var waitSelectorOptions = new PageWaitForSelectorOptions
            {
                Strict = true,
                Timeout = 5000,
                State = WaitForSelectorState.Attached,
                
            };
            var svgChartElement = await page.WaitForSelectorAsync("svg", waitSelectorOptions);

            var ssOptions = new ElementHandleScreenshotOptions { OmitBackground = true };
            byte[] pngChartBytes = await svgChartElement.ScreenshotAsync(ssOptions);

            await page.CloseAsync();

            return pngChartBytes;
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                await _browser?.CloseAsync();
                _playwright?.Dispose();
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while disposing {nameof(BrowserImageConverter)}", ex);
                return;
            }

            _logger.Info($"{nameof(BrowserImageConverter)} disposed successfuly");
        }
    }
}
