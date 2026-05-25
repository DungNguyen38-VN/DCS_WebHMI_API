using AutoMapper;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Domain.Entities;

namespace DCS_WebHMI.Application.RollReport.Mapping
{
    public class RollReportMappingProfile : Profile
    {
        public RollReportMappingProfile()
        {
            CreateMap<ROLLDATAHISTORY, RollHistoryDto>()
                // 基础字段
                .ForMember(d => d.actionTime, o => o.MapFrom(s => s.ACTIONTIME))
                .ForMember(d => d.action, o => o.MapFrom(s => s.ACTION))
                .ForMember(d => d.rollId, o => o.MapFrom(s => s.ROLLID))

                // 尺寸与温度
                .ForMember(d => d.diameter, o => o.MapFrom(s => s.DIAMETER))
                .ForMember(d => d.initTemp, o => o.MapFrom(s => s.INITTEMP))

                // 操作信息
                .ForMember(d => d.mMachine, o => o.MapFrom(s => s.MMACHINE))
                .ForMember(d => d.mOsUser, o => o.MapFrom(s => s.MOSUSER))
                .ForMember(d => d.mProcess, o => o.MapFrom(s => s.MPROCESS))
                .ForMember(d => d.mSessionId, o => o.MapFrom(s => s.MSESSIONID))
                .ForMember(d => d.mTerminal, o => o.MapFrom(s => s.MTERMINAL))
                .ForMember(d => d.mUser, o => o.MapFrom(s => s.MUSER))
                .ForMember(d => d.mop, o => o.MapFrom(s => s.MOP))

                // 状态
                .ForMember(d => d.newStat, o => o.MapFrom(s => s.NEWSTAT))
                .ForMember(d => d.oldStat, o => o.MapFrom(s => s.OLDSTAT))
                .ForMember(d => d.program, o => o.MapFrom(s => s.PROGRAM))

                // 辊属性
                .ForMember(d => d.rollClass, o => o.MapFrom(s => s.ROLLCLASS))
                .ForMember(d => d.rollPos, o => o.MapFrom(s => s.ROLLPOS))
                .ForMember(d => d.rollPropertyClass, o => o.MapFrom(s => s.ROLLPROPERTYCLASS))
                .ForMember(d => d.rollType, o => o.MapFrom(s => s.ROLLTYPE))

                // 轧制产量统计
                .ForMember(d => d.rolledCoils, o => o.MapFrom(s => s.ROLLEDCOILS))
                .ForMember(d => d.rolledLength, o => o.MapFrom(s => s.ROLLEDLENGTH))
                .ForMember(d => d.rolledStrips, o => o.MapFrom(s => s.ROLLEDSTRIPS))
                .ForMember(d => d.rolledWeight, o => o.MapFrom(s => s.ROLLEDWEIGHT))
                .ForMember(d => d.rolledWeldSeams, o => o.MapFrom(s => s.ROLLEDWELDSEAMS))

                // 表面粗糙度
                .ForMember(d => d.roughness, o => o.MapFrom(s => s.ROUGHNESS))

                // 辊形
                .ForMember(d => d.shapeX1, o => o.MapFrom(s => s.SHAPEX1))
                .ForMember(d => d.shapeX2, o => o.MapFrom(s => s.SHAPEX2))
                .ForMember(d => d.shapeX3, o => o.MapFrom(s => s.SHAPEX3))

                // 垫片与机架
                .ForMember(d => d.shimM, o => o.MapFrom(s => s.SHIMM))
                .ForMember(d => d.standId, o => o.MapFrom(s => s.STANDID))

                // 时间
                .ForMember(d => d.toc, o => o.MapFrom(s => s.TOC))
                .ForMember(d => d.tom, o => o.MapFrom(s => s.TOM));
        }
    }
}