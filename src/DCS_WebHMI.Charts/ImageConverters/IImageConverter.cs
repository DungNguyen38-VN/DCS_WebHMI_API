using System.Threading.Tasks;

namespace WebHMI.API.Charts.ImageConverters
{
    public interface IImageConverter
    {
        Task<byte[]> ConvertSvgToPngAsync(string svgchart);
    }
}
