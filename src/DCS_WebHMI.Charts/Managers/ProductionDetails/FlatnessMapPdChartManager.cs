using Abp.EntityFrameworkCore;
using Abp.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using WebHMI.API.Charts.Enums;
using WebHMI.API.Charts.Managers.Abstract;
using WebHMI.API.Charts.Models;
using WebHMI.API.Charts.Services;
using WebHMI.API.Charts.Templates;
using WebHMI.DataCore;
using WebHMI.PRDB;
using WebHMI.PRDB.Dbo;

namespace WebHMI.API.Charts.Managers.ProductionDetails
{
	public sealed class FlatnessMapPdChartManager : ChartManagerFacade
	{
		private readonly IDbContextProvider<PrdbContext> _prdbDbProvider;

		public FlatnessMapPdChartManager(
			ChartsPersistence chartsPersistence,
			ChartGenerator nodeChartGenerator,
			IDbContextProvider<PrdbContext> contextProvider,
			DataCoreService dcService
			) : base(
				chartsPersistence,
				contextProvider,
				nodeChartGenerator,
				dcService)
		{
			_prdbDbProvider = contextProvider;
		}

		public override ChartType ChartType => ChartType.Flatness;

		protected override async Task<ChartRawData> CreateChartRawDataAsync(Me me)
		{
			var chartRawData = new MapChartRawData(1490, 300);
			var prdbContext = _prdbDbProvider.GetDbContext();
			var measurements = new Dictionary<double, float[]>();

			var mesId = "1";
			var materials = new List<metals.datacore.Material>();

			try
			{
				materials = await _dcService.GetMaterial(me.ExtId, mesId);
			}
			catch (UserFriendlyException)
			{
				throw new NotConnectedToApiException("Not connected to external API.");
			}

			if (!materials.Any())
			{
				mesId = "2"; // workaround for known DataCore bug
				materials = await _dcService.GetMaterial(me.ExtId, mesId);

				if (!materials.Any())
				{
					throw new ChartDataNotFoundException("No data for current material.");
				}
			}

			try
			{
				measurements = await _dcService.SelectFlatnessAsync(me.ExtId, mesId);
			}
			catch (UserFriendlyException)
			{
				throw new ChartDataNotFoundException("No data for current material.");
			}
			//int lastYMeasurementIndex = measurements[0].Length - 1;
			//for (int i = 0; i < measurements[0].Length; i++)
			//{
			//	if (measurements[0][i] is null)
			//	{
			//		lastYMeasurementIndex = i - 1;
			//		break;
			//	}
			//}
			List<MapChartMeasurement> chartMeasurements = new();
			foreach (var measurement in measurements)
			{
				var tmp = measurement.Value.Where(x => x != 0).ToArray();
				int i = 0;
				foreach(var t in tmp)
				//for (int i = 0; i < measurement.Value.Length; i++)
				{
					chartMeasurements.Add(new()
					{
						Length = measurement.Key,
						Width = i,
						Value = tmp[i]
					});
					i++;
				}
			}

			chartRawData.AddCompressedMeasurements(chartMeasurements);
			//chartRawData.AddMeasurements(chartMeasurements);

			return chartRawData;
		}

		protected override ChartTemplate CreateChartTemplate(ChartRawData chartRawData)
			=> new MapChartTemplate(chartRawData as MapChartRawData);
	}

	
}
