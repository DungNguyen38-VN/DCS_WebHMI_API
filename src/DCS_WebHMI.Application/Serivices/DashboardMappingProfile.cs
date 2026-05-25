using AutoMapper;
using DCS_WebHMI.Domain.Result;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using System;

namespace DCS_WebHMI.Dashboard
{
    public class DashboardMappingProfile : Profile
    {
        public DashboardMappingProfile()
        {
            // Daily Production
            CreateMap<DailyProductionResult, DailyProductionDto>()
                .ForMember(d => d.day, opt => opt.MapFrom(s => s.Day))
                .ForMember(d => d.totalWeight, opt => opt.MapFrom(s => s.TotalWeight))
                .ForMember(d => d.totalEntryWeight, opt => opt.MapFrom(s => s.TotalEntryWeight))
                .ForMember(d => d.coilCount, opt => opt.MapFrom(s => s.CoilCount))
                .ForMember(d => d.yieldRate, opt => opt.MapFrom(s => s.YieldRate));

            // Crew Stat
            CreateMap<CrewStatResult, CrewStatDto>()
                .ForMember(d => d.crew, opt => opt.MapFrom(s => s.Crew))
                .ForMember(d => d.coilCount, opt => opt.MapFrom(s => s.CoilCount))
                .ForMember(d => d.totalWeight, opt => opt.MapFrom(s => s.TotalWeight))
                .ForMember(d => d.yieldRate, opt => opt.MapFrom(s => s.YieldRate));

            // Steel Grade Pie
            CreateMap<SteelGradePieResult, SteelGradePieDto>()
                .ForMember(d => d.grade, opt => opt.MapFrom(s => s.Grade))
                .ForMember(d => d.count, opt => opt.MapFrom(s => s.Count));

            // Area Downtime
            CreateMap<AreaDowntimeResult, AreaDowntimeDto>()
                .ForMember(d => d.area, opt => opt.MapFrom(s => s.Area))
                .ForMember(d => d.totalDuration, opt => opt.MapFrom(s => s.TotalDuration));

            // Daily Defect
            CreateMap<DailyDefectResult, DailyDefectDto>()
                .ForMember(d => d.day, opt => opt.MapFrom(s => s.Day))
                .ForMember(d => d.defectCount, opt => opt.MapFrom(s => s.DefectCount))
                .ForMember(d => d.totalLength, opt => opt.MapFrom(s => s.TotalLength));

            // Daily Quality Rate
            CreateMap<DailyQualityRateResult, DailyQualityRateDto>()
                .ForMember(d => d.day, opt => opt.MapFrom(s => s.Day))
                .ForMember(d => d.avgQualifiedRate, opt => opt.MapFrom(s => s.AvgQualifiedRate));

            // Coil Detail
            CreateMap<CoilDetailResult, CoilDetailDto>()
                .ForMember(d => d.extId, opt => opt.MapFrom(s => s.EXTID))
                .ForMember(d => d.prodEnd, opt => opt.MapFrom(s => s.PRODEND))
                .ForMember(d => d.weight, opt => opt.MapFrom(s => s.WEIGHT))
                .ForMember(d => d.entryWeight, opt => opt.MapFrom(s => s.ENTYR_WEIGHT))
                .ForMember(d => d.coilLength, opt => opt.MapFrom(s => s.COILLENGTH))
                .ForMember(d => d.hclassInd0, opt => opt.MapFrom(s => s.HCLASSM_IND0))
                .ForMember(d => d.hclassInd1, opt => opt.MapFrom(s => s.HCLASSM_IND1))
                .ForMember(d => d.hclassInd2, opt => opt.MapFrom(s => s.HCLASSM_IND2))
                .ForMember(d => d.hclassInd3, opt => opt.MapFrom(s => s.HCLASSM_IND3))
                .ForMember(d => d.hclassInd4, opt => opt.MapFrom(s => s.HCLASSM_IND4))
                .ForMember(d => d.hclassInd5, opt => opt.MapFrom(s => s.HCLASSM_IND5))
                .ForMember(d => d.crew, opt => opt.MapFrom(s => s.CREW))
                .ForMember(d => d.alloyCode, opt => opt.MapFrom(s => s.ALLOYCODE));
        }
    }
}