using Abp.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebHMI.API.Charts.Enums;
using WebHMI.API.Charts.Managers.Abstract;
using WebHMI.API.Charts.Models;
using WebHMI.API.Charts.Services;
using WebHMI.API.Charts.Templates;
using WebHMI.PRDB;
using WebHMI.PRDB.Dbo;
using Abp.UI;
using WebHMI.API.Charts.Model.Internal;


namespace WebHMI.API.Charts.Managers.ProductionHistory
{
    public sealed class TCMExitThicknessBigChartManager : ChartManagerFacade
    {
		private readonly IDbContextProvider<PrdbContext> _prdbDbProvider;

		public TCMExitThicknessBigChartManager(
			ChartsPersistence chartsPersistence,
			ChartGenerator nodeChartGenerator,
			IDbContextProvider<PrdbContext> prdbDbProvider,
			DataCoreService dcService
			) : base(
				chartsPersistence,
				prdbDbProvider,
				nodeChartGenerator,
				dcService)
		{
			_prdbDbProvider = prdbDbProvider;
		}

		public override ChartType ChartType => ChartType.ExitThickness;

		protected override async Task<ChartRawData> CreateChartRawDataAsync(Me me)
		{

			var chartRawData = new MultipleLineChartRawData(1400, 300);
			var prdbContext = _prdbDbProvider.GetDbContext();
			var edOrdEnt = prdbContext.EdOrdEnts
				.FirstOrDefault(x => x.MeId == me.MeId && x.Source == "E");

			//double setpoint = edOrdEnt?.HExit ?? throw new ChartDataNotFoundException("Setpoint value not found in database");
			//setpoint = Math.Round(setpoint, 7);
			//double toleranceMin = edOrdEnt.HExitMin ?? throw new ChartDataNotFoundException("Min. tolerance value not found in database");
			//toleranceMin = Math.Round(toleranceMin, 7);
			//double toleranceMax = edOrdEnt.HExitMax ?? throw new ChartDataNotFoundException("Max. tolerance value not found in database");
			//toleranceMax = Math.Round(toleranceMax, 7);

			//chartRawData.SetpointValue = setpoint;
			//chartRawData.SetpointToleranceMax = toleranceMax;
			//chartRawData.SetpointToleranceMin = toleranceMin;
			//chartRawData.AxisYMax = setpoint + 2 * toleranceMax;
			//chartRawData.AxisYMin = setpoint - 2 * toleranceMax;

			var result = new Dictionary<float, float>();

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
				result = await _dcService.SelectThicknessAsync(me.ExtId, mesId);
			}
			catch (UserFriendlyException)
			{
				throw new ChartDataNotFoundException("No data for current material.");
			}

			var data = result
				.OrderBy(x => x.Key)
				.Select(x => new LineChartPointItem()
				{
					X = x.Key,
					Y = x.Value
				}).ToList();
			var tmp2 = dif(data.Select(x => x.X).ToList());
			var chartValues = new List<LineChartPointItem>();
			for (int i = 0; i < data.Count - 1; i++)
			{
				chartValues.Add(data[i]);
				var tmp = data[i];
				if (data[i + 1].X - data[i].X > 1)
				{
					var gap = data[i + 1].X - data[i].X - 1;
					var start = data[i];
					var end = data[i + 1];
					double step = (double)(end.Y - start.Y) / (gap + 1);
					for (int j = 1; j <= gap; j++)
					{
						chartValues.Add(new LineChartPointItem()
						{
							X = start.X + j,
							Y = (float)(start.Y + j * step),
						});
					}
				}
			}
			chartValues.Add(data.Last());
			var tmp3 = dif(chartValues.Select(x=>x.X).ToList());

			#region old DC access via DB directly
			//var materialId = dcContext.Materials.Where(x => x.Meid == me.MeId && x.Filetype == "entry")
			//									.FirstOrDefault();

			//if (materialId == null)
			//	throw new ChartDataNotFoundException("Material not found in DataCore");
			//var data = dcContext.IbaSegmentExitstand248s
			//	.Where(x => x.Materialid == materialId.Id)
			//	.Select(x => new { hX = x.Hx.HasValue ? x.Hx.Value : 0, Length = (int)x.Length })
			//	.GroupBy(x => x.Length)
			//	.OrderBy(x => x.Key)
			//	.Select(x => new LineChartPointItem()
			//	{
			//		X = x.Key,
			//		Y = x.Average(e => e.hX) * 1000
			//	}).ToList();
			//var jsonChartData = JsonConvert.SerializeObject(data);
			#endregion


			//double setpoint = result.Values.Average();
			//setpoint = Math.Round(setpoint, 7);
			//double toleranceMin = result.Values.Min();
			//toleranceMin = Math.Round(toleranceMin, 7);
			//double toleranceMax = result.Values.Max();
			//toleranceMax = Math.Round(toleranceMax, 7);
			double setpoint = edOrdEnt?.HExit ?? throw new ChartDataNotFoundException("Setpoint value not found in database");
			setpoint = Math.Round(setpoint, 7);
			double toleranceMin = edOrdEnt.HExitMin ?? throw new ChartDataNotFoundException("Min. tolerance value not found in database");
			toleranceMin = Math.Round(toleranceMin, 7);
			double toleranceMax = edOrdEnt.HExitMax ?? throw new ChartDataNotFoundException("Max. tolerance value not found in database");
			toleranceMax = Math.Round(toleranceMax, 7);

			chartRawData.SetpointValue = setpoint;
			chartRawData.SetpointToleranceMax = toleranceMax;
			chartRawData.SetpointToleranceMin = toleranceMin;
			chartRawData.AxisYMax = setpoint + 2 * toleranceMax;
			chartRawData.AxisYMin = setpoint - 2 * toleranceMax;

			//chartRawData.MeasurementLines.Add(new ChartMeasurementLine(chartValues, ChartLineType.PrimaryBlue));
			chartRawData.AddCompressedMeasurementLine(chartValues, ChartLineType.PrimaryBlue);
			//chartRawData.MeasurementLines.Add(new ChartMeasurementLine(data, ChartLineType.PrimaryBlue) { });
			var tmp4 = dif(chartRawData.MeasurementLines[0].Points.Select(x => x.X).ToList());
			chartRawData.MultiplyYValues(1_000);
			//chartRawData.RoundMinMaxValues(2);
			chartRawData.AxisYUnit = "Thickness [mm]";

			return chartRawData;
		}
		
        protected override ChartTemplate CreateChartTemplate(ChartRawData chartRawData)
            => new ThicknessChartConfiguration(chartRawData as MultipleLineChartRawData);

		List<float> dif(List<float> list)
		{
			var wynik = new List<float>();

			for (int i = 0; i < list.Count - 1; i++)
			{
				wynik.Add(list[i + 1] - list[i]);
			}

			return wynik;
		}
	}
}
