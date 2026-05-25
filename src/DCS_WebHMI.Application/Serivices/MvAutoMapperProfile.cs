using AutoMapper;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DcsWebHmi.MV
{
    public class MvAutoMapperProfile : Profile
    {
        public MvAutoMapperProfile()
        {
            // 示例：若未来需要从实体映射
            // CreateMap<MVSPRODUCTION, CoilOptionDto>();
            // CreateMap<MVSCONFIG, MeasurementOptionDto>();
            // CreateMap<MVSPRODUCTIONVALUE, CurvePointDto>();
        }
    }
}