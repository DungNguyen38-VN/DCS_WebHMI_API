using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore;
using Abp.Runtime.Caching;
using Abp.UI;
using metals.datacore;
using metals.datacore.messages.core.v1;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using WebHMI.API.Charts.Enums;
using WebHMI.API.Charts.Models;
using WebHMI.API.Charts.Services;
using WebHMI.API.Charts.Templates;
using WebHMI.PRDB;
using WebHMI.PRDB.Dbo;

public record MaterialKey(long MeId, string MatType);

public class MVPoint
{
	public float?[] MeasuredValues { get; }
	public float Length { get; }

	public MVPoint(float length, float?[] measuredValues)
	{
		MeasuredValues = measuredValues;
		Length = length;
	}
}

namespace WebHMI.API.Charts.Managers.Abstract
{
	public abstract class ChartManagerFacade
	{
		private static readonly Dictionary<ChartType, Type> _chartTypeRegistry = new();

		private readonly ChartsPersistence _chartsPersistence;
		private readonly IDbContextProvider<PrdbContext> _contextProvider;
		private readonly ChartGenerator _chartGenerator;
		private readonly ITypedCache<MaterialKey, VMatStructEntry> _entryMatStructCache;
		protected readonly DataCoreService _dcService;



		protected ChartManagerFacade(
			ChartsPersistence chartsPersistence,
			IDbContextProvider<PrdbContext> contextProvider,
			ChartGenerator nodeChartGenerator,
			DataCoreService dcService
			)
		{
			RegisterSubChartManager();

			_contextProvider = contextProvider;

			var cacheManager = IocManager.Instance.ResolveAsDisposable<ICacheManager>().Object;
			_entryMatStructCache = cacheManager.GetCache<MaterialKey, VMatStructEntry>(ChartsModule.EntryMatStructsCacheName);

			_chartsPersistence = chartsPersistence;
			_chartGenerator = nodeChartGenerator;
			_dcService = dcService;
		}

		public async Task CreateChartAsync(Me me)
		{
			//var entryMatStruct = await GetEntryMatStructCache(request.MeId, request.MatType);

			ChartRawData chartRawData;

			try
			{
				chartRawData = await CreateChartRawDataAsync(me);
			}
			catch (ChartDataNotFoundException e)
			{
				await TryCreateChartNoDataFile(me, e.Message);
				throw;
			}
			catch (NotConnectedToApiException e)
			{
				string reason = "Not connected to external API.";
				throw new ChartDataNotFoundException(reason);
			}

			if (!chartRawData.HasAtLeastOneMeasurement)
			{
				string reason = "Measurements not found in the database";
				await TryCreateChartNoDataFile(me, reason);
				throw new ChartDataNotFoundException(reason);
			}

			var chartTemplate = CreateChartTemplate(chartRawData);
			
			string svgChart = await _chartGenerator.GenerateSvgChartAsync(chartTemplate);

			string chartFileName = GetUniqueChartFileName(me);
			await _chartsPersistence.SaveAsync(ChartDirectoryName, chartFileName, svgChart);
		}

		public async Task<byte[]> GetChartAsync(Me me)
		{
			//var entryMatStruct = await GetEntryMatStructCache(request.MeId, request.MatType);
			string chartFileName = GetUniqueChartFileName(me);
			return await _chartsPersistence.GetAsync(ChartDirectoryName, chartFileName);
		}

		public abstract ChartType ChartType { get; }

		protected abstract Task<ChartRawData> CreateChartRawDataAsync(Me me);
		protected abstract ChartTemplate CreateChartTemplate(ChartRawData chartRawData);

		protected async Task<List<MVPoint>> GetMeasurementsAsync(VMatStructEntry entryMatStruct,
			string measurementName, short passNo = 0)
		{
			return new List<MVPoint>();
			//return await _adhAccessService.GetMeasurementsAsync(entryMatStruct.Enorextid, entryMatStruct.Enormeid,
			//	entryMatStruct.Enorcreator, entryMatStruct.Enormesid ?? 1, measurementName, passNo);
		}

		//protected short GetLastProducedRmPass(Spord1pc spord1pc)
		//{
		//	if (spord1pc.Actpassno is null || spord1pc.Prodstepset is null)
		//		throw new ChartDataNotFoundException("Last pass values not found in database");

		//	if (spord1pc.Actpassno == spord1pc.Prodstepset)
		//	{
		//		return spord1pc.Actpassno.Value;
		//	}
		//	else
		//	{
		//		if (spord1pc.Actpassno > 0)
		//		{
		//			return spord1pc.Actpassno.Value;
		//		}
		//		else
		//		{
		//			return spord1pc.Prodstepset.Value;
		//		}
		//	}
		//}

		protected (string leadingMeasName, string secondaryMeasName) GetMeasurementPriority(short? leadingSignalFlag, string signal1MeasName, string signal2MeasName)
		{
			ValidateLeadingSignal(leadingSignalFlag);

			return leadingSignalFlag switch
			{
				1 => (signal1MeasName, signal2MeasName),
				2 => (signal2MeasName, signal1MeasName),
				_ => throw new ChartDataNotFoundException("Incorrect handling of measurement signal flag"),
			};
		}

		//protected async ValueTask<HmiVProductionDatum> GetProdDataCache(long enOrMeId)
		//{
		//	return await _prodDataCache.GetAsync(enOrMeId, async ()
		//			=> await _prodDataRepository.FirstOrDefaultAsync(x => x.Enormeid == enOrMeId)
		//		);
		//}

		protected async ValueTask<VMatStructEntry> GetEntryMatStructCache(long meId, string matType)
		{
			return await _entryMatStructCache.GetAsync(new MaterialKey(meId, matType), async ()
					=> await _contextProvider.GetDbContext().GetMaterialEntryStruct(meId, matType)
				);
		}

		private string ChartDirectoryName => ChartType.ToString();
		private string GetUniqueChartFileName(Me entryMatStruct) => $"{entryMatStruct.ExtId}_{ChartType}";

		private void RegisterSubChartManager()
		{
			var derivedType = GetType();

			if (_chartTypeRegistry.TryGetValue(ChartType, out var registeredType) && registeredType != derivedType)
				throw new InvalidOperationException($"The {nameof(ChartType)} '{ChartType}' is already associated with '{registeredType.Name}' and it can't be used in '{derivedType.Name}'");

			_chartTypeRegistry[ChartType] = derivedType;
		}

		private async ValueTask TryCreateChartNoDataFile(Me me, string reason)
		{
			if (await MaterialWillNoLongerHaveMeasurementsAsync())
				await _chartsPersistence.CreateNoDataFileAsync(ChartDirectoryName, GetUniqueChartFileName(me), reason);
		}

		private async ValueTask<bool> MaterialWillNoLongerHaveMeasurementsAsync()//VMatStructEntry entryMatStruct)
		{
			return true;
			//var finalProdData = (await GetProdDataCache(entryMatStruct.EnOrMeId))?.Finalproddata;
			//return finalProdData == 1;
		}

		private void ValidateLeadingSignal(short? leadingSignalFlag)
		{
			if (leadingSignalFlag is null || leadingSignalFlag == 0)
				throw new ChartDataNotFoundException("Measurement signal flag value not found in the database");

			if (leadingSignalFlag != 1 && leadingSignalFlag != 2)
				throw new ChartDataNotFoundException("Wrong measurement signal flag value");
		}

	}
}
