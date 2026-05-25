using Jering.Javascript.NodeJS;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Abp.Dependency;
using WebHMI.API.Charts.Templates;
using System.Threading;
using System.IO;

namespace WebHMI.API.Charts.Services
{
    /// <summary>
    /// StaticNodeJSService's invoke methods are thread-safe.
    /// </summary>
    public class ChartGenerator : ISingletonDependency
    {
        private readonly ChartsModuleConfiguration _chartModuleConfiguration;
		private static int _triggeredGenerationsCounter = 0;

		public ChartGenerator(ChartsModuleConfiguration chartModuleConfiguration)
        {
            _chartModuleConfiguration = chartModuleConfiguration;
        }

        public async Task<string> GenerateSvgChartAsync(ChartTemplate chartTemplate)
		{
			Interlocked.Increment(ref _triggeredGenerationsCounter);
			var jsonChartData = JsonConvert.SerializeObject(chartTemplate);
            var generatedChart = await StaticNodeJSService.InvokeFromFileAsync<string>(
                _chartModuleConfiguration.GeneratorModulePath,
                args: new object[] { jsonChartData, chartTemplate.WidthPx, chartTemplate.HeightPx });

			Interlocked.Decrement(ref _triggeredGenerationsCounter);
			if (_triggeredGenerationsCounter == 0)
				StaticNodeJSService.DisposeServiceProvider();

			return generatedChart;
		}
    }
}
