using Abp.Dependency;
using Castle.Core.Logging;
using Svg;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebHMI.API.Charts.ImageConverters
{
    public class SvgImageConverter : IImageConverter
    {
        public SvgImageConverter()
        {
            var logger = IocManager.Instance.Resolve<ILoggerFactory>().Create(GetType());
            logger.Info($"Created {nameof(SvgImageConverter)}");
        }

        public Task<byte[]> ConvertSvgToPngAsync(string svgchart)
        {
            using var ouptuStream = new MemoryStream();
            var svgDocument = SvgDocument.FromSvg<SvgDocument>(svgchart);
            var bitmap = svgDocument.Draw();
            bitmap.Save(ouptuStream, ImageFormat.Png);
            return Task.FromResult(ouptuStream.ToArray());
        }
    }
}
