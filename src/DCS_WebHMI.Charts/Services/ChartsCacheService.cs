using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.EntityFrameworkCore;
using Abp.Events.Bus.Handlers;
using Abp.Json;
using metals.datacore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebHMI.API.Charts.Managers.Abstract;
using WebHMI.API.Charts.Models;
using WebHMI.L2Adapter;
using WebHMI.L2Adapter.Dtos;
using WebHMI.PRDB;
using WebHMI.PRDB.Dbo;
using Microsoft.Extensions.Configuration;
using ProtoBuf.Meta;
using Abp.UI;

namespace WebHMI.API.Charts.Services
{
    public class ChartsCacheService : IAsyncEventHandler<EventWrapper<HmiRefresh>>, ITransientDependency
    {
        private readonly ILogger<ChartsCacheService> _logger;
        private readonly IIocResolver _iocResolver;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
		private readonly IDbContextProvider<PrdbContext> _dbContextProvider;
		public ChartsCacheService(
            ILogger<ChartsCacheService> logger,
            IIocResolver iocResolver,
            IUnitOfWorkManager unitOfWorkManager,
			IDbContextProvider<PrdbContext> dbContextProvider)
        {
            _logger = logger;
            _iocResolver = iocResolver;
            _unitOfWorkManager = unitOfWorkManager;
			_dbContextProvider = dbContextProvider;
		}

		public async Task HandleEventAsync(EventWrapper<HmiRefresh> eventData)
        {
			using (var uow = _unitOfWorkManager.Begin())
			{
				if (eventData?.Data?.meCode is null || !eventData.Data.eventKey.Contains("PRODD"))
					return;

				_logger.LogDebug($"Received PRODD event to generate prerendered charts with " +
					$"meId: {eventData.Data.meCode.meId} and matType: {eventData.Data.meCode.meTyp}");

				//check if MeCode in event is OR (then do it only for OR) or exit PH (then seek all OR included and request chart for each one)
				var prdbContext = _dbContextProvider.GetDbContext();
				var me = await prdbContext.Mes
					.Where(x => x.MeId == eventData.Data.meCode.actual.meId)
					.FirstOrDefaultAsync();

				if (me != null && me.MeTyp == "OR")
				{
					await GeneratePrerenderedCharts(eventData.Data.meCode.extId)
					.ConfigureAwait(false); // SynchronizationContext isn't null, and it caused a deadlock before
				}

				else if (me.MeCreator == "PC" && me.MeTyp == "PH")
				{
					var orders = await prdbContext.VMatStructExits
						.Where(x => x.ExPhMeId == me.MeId)
						.Select(x => x.EnOrExtId)
						.ToListAsync()
						?? throw new UserFriendlyException("No orders found.");

					foreach (var order in orders)
					{
						await GeneratePrerenderedCharts(order)
						.ConfigureAwait(false); // SynchronizationContext isn't null, and it caused a deadlock before
					}

				}
				else
				{
					_logger.LogError("Unhandled set of parameters for chart generation");
					throw new Exception("Unhandled set of parameters for chart generation");
				}
				await uow.CompleteAsync();
			}
        }

        public async Task<byte[]> GetChartAsync(GetChartRequest request)
        {
            using var scope = _iocResolver.CreateScope();
            var chartManager = scope.ResolveAll<ChartManagerFacade>()
                .FirstOrDefault(x => x.ChartType == request.ChartType);

            if (chartManager is null)
            {
                _logger.LogError("Chart manager isn't implemented");
                throw new NotImplementedException("Chart manager isn't implemented");
			}
			var me = ResolveMe(request);
			
			byte[] chart = await chartManager.GetChartAsync(me);
			if (chart is not null)
                return chart;

            _logger.LogWarning($"Chart cache doesn't exist. Trying to generate chart for: {request.ToJsonString()}");
            await chartManager.CreateChartAsync(me);

            return await chartManager.GetChartAsync(me);
        }

		private Me ResolveMe(GetChartRequest request) 
		{
			//throw new NotImplementedException("This function needs to be adapted for the Tosyali project");

			var prdbContext = _dbContextProvider.GetDbContext();
			//var vMatStructComplete = prdbContext.VMatStructCompletes.Where(x=>x.EnOrExtId == request.ExtId).SingleOrDefault();
			////var vMatStructComplete = prdbContext.GetExitVMatStructComplete(request.ExtId, request.MatType);
			//var vMatStructEntry = prdbContext.VMatStructEntries.FirstOrDefault(x=>x.EnOrExtId == vMatStructComplete.EnOrExtId);
			//if(vMatStructEntry.OriMeId != null)
			//{
			//	return prdbContext.Mes.Where(x => x.MeId == vMatStructEntry.OriMeId).FirstOrDefault();
			//}
			//return prdbContext.Mes.Where(x => x.MeId == vMatStructEntry.EnOrMeId).FirstOrDefault();


			var me = prdbContext.Mes.Where(x => x.ExtId == request.ExtId && x.MeTyp == request.MatType).FirstOrDefault();
			return me;
		}

		private async Task GeneratePrerenderedCharts(string extId)
        {
			using var scope = _iocResolver.CreateScope();

			var chartRequest = new GetChartRequest
			{
				ExtId = extId,
				MatType = "OR"
			};

			using (var unitOfWork = _unitOfWorkManager.Begin())
			{
				var chartManagers = scope.ResolveAll<ChartManagerFacade>();
				_logger.LogDebug($"Found managers types to generate prerendered charts: " +
					$"[{string.Join(", ", chartManagers.Select(x => x.ChartType.ToString()))}]");

				foreach (var chartManager in chartManagers)
				{
					await CreateChartAsync(chartManager, chartRequest);
				}

				await unitOfWork.CompleteAsync();
			}
		}

        private async Task CreateChartAsync(ChartManagerFacade manager, GetChartRequest request)
        {
            string jsonRequest = request.ToJsonString();
            string managerName = $"{manager.ChartType} manager";
            try
            {
                _logger.LogDebug($"[{managerName}] Checking whether chart exists for: '{jsonRequest}'");
				var me = ResolveMe(request);
                byte[] chart = await manager.GetChartAsync(me);

                if (chart is not null)
                {
                    _logger.LogDebug($"[{managerName}] Tried to generate chart ahead of time, but chart for " +
                        $"request '{jsonRequest}' was already generated");
                    return;
                }

                _logger.LogDebug($"[{managerName}] Chart doens't exists for: '{jsonRequest}'. Trying to generate...");
                await manager.CreateChartAsync(me);
            }
            catch (ChartDataNotFoundException ex)
            {
                _logger.LogWarning($"[{managerName}] No data to generate chart ahead of time for: '{jsonRequest}'. Reason: '{ex.Message}'");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[{managerName}] Error while creating chart ahead of time for request: '{jsonRequest}'");
            }
        }
    }
}
