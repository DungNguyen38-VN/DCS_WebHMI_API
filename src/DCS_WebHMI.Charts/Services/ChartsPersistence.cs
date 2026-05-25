using Abp.Dependency;
using Castle.Core.Logging;
using System;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WebHMI.API.Charts;
using WebHMI.API.Charts.Enums;
using WebHMI.API.Charts.ImageConverters;
using WebHMI.API.Charts.Models;

namespace WebHMI.API.Charts.Services
{
    public class ChartsPersistence : ITransientDependency
    {
        private readonly SemaphoreSlim _semaphore = new(1, 1);
        private readonly ChartsModuleConfiguration _configuration;
        private readonly IImageConverter _imageConverter;
        private readonly ILogger _logger;

        public ChartsPersistence(
            ChartsModuleConfiguration configuration,
            IImageConverter imageConverter,
            ILogger logger)
        {
            _configuration = configuration;
            _imageConverter = imageConverter;
            _logger = logger;
        }

        public async Task SaveAsync(string chartDirectoryName, string fileName, string svgChart)
        {
            _logger.Debug($"[{chartDirectoryName} - {nameof(SaveAsync)}] Started");

            string directoryPath = Path.Combine(_configuration.PersistenceDirectory, chartDirectoryName);

            string pngName = $"{fileName}.{ChartFormat.Png.ToString().ToLower()}";
            string pngPath = Path.Combine(directoryPath, pngName);
            byte[] pngChartBytes = await _imageConverter.ConvertSvgToPngAsync(svgChart);

            await _semaphore.WaitAsync();
            try
            {
                _logger.Debug($"[{chartDirectoryName} - {nameof(SaveAsync)}] Entered thread lock");

                Directory.CreateDirectory(directoryPath);
                await File.WriteAllBytesAsync(pngPath, pngChartBytes);
            }
            finally
            {
                _semaphore.Release();
                _logger.Debug($"[{chartDirectoryName} - {nameof(SaveAsync)}] Released thread lock");
            }
        }

        public async Task CreateNoDataFileAsync(string chartDirectoryName, string fileName, string reason)
        {
            _logger.Debug($"[{chartDirectoryName} - {nameof(CreateNoDataFileAsync)}] Started");

            string directoryPath = Path.Combine(_configuration.PersistenceDirectory, chartDirectoryName);
            string ndFilename = $"{fileName}.nd";
            var ndPath = Path.Combine(directoryPath, ndFilename);

            await _semaphore.WaitAsync();
            try
            {
                _logger.Debug($"[{chartDirectoryName} - {nameof(CreateNoDataFileAsync)}] Entered thread lock");

                Directory.CreateDirectory(directoryPath);

                // Create the file and write the reason to it
                await using var streamWriter = new StreamWriter(ndPath, false);
                await streamWriter.WriteAsync(reason);
            }
            finally
            {
                _semaphore.Release();
                _logger.Debug($"[{chartDirectoryName} - {nameof(CreateNoDataFileAsync)}] Released thread lock");
            }
        }

        public async Task<byte[]> GetAsync(string chartDirectoryName, string fileName)
        {
            _logger.Debug($"[{chartDirectoryName} - {nameof(GetAsync)}] Started");

            string directoryPath = Path.Combine(_configuration.PersistenceDirectory, chartDirectoryName);

            string ndFilename = $"{fileName}.nd";
            var ndPath = Path.Combine(directoryPath, ndFilename);

            await _semaphore.WaitAsync();
            try
            {
                _logger.Debug($"[{chartDirectoryName} - {nameof(GetAsync)}] Entered lock");

                if (File.Exists(ndPath))
                {
                    string reason = "No data file was found, the material exists in the database with incomplete data. " + await File.ReadAllTextAsync(ndPath);
                    _logger.Debug($"[{chartDirectoryName} - {nameof(GetAsync)}] No data file found, finished");
                    throw new ChartDataNotFoundException(reason);
                }

                var chartPath = Path.Combine(directoryPath, $"{fileName}.png");

                if (!File.Exists(chartPath))
                {
                    _logger.Debug($"[{chartDirectoryName} - {nameof(GetAsync)}] File doesn't exist, finished");
                    return null;
                }

                _logger.Debug($"[{chartDirectoryName} - {nameof(GetAsync)}] File found, finished");
                return await File.ReadAllBytesAsync(chartPath);
            }
            finally
            {
                _semaphore.Release();
                _logger.Debug($"[{chartDirectoryName} - {nameof(GetAsync)}] Released thread lock");
            }
        }
    }
}
