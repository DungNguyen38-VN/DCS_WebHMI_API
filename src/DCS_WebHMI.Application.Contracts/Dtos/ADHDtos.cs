// DCS_WebHMI.Application.Contracts.Shared/Dtos/ADHDtos.cs
using System;
using System.Collections.Generic;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos

{
    /// <summary>
    /// 测量值选项 DTO（增强版）
    /// </summary>
    //public class MeasurementValueOptionDto
    //{
    //    public string valueName { get; set; }
    //    public string longName { get; set; }
    //    public string unit { get; set; }
    //    public int locationCode { get; set; }
    //    public string priority { get; set; }        // 优先级
    //    public bool isCommonlyUsed { get; set; }    // 是否常用
    //}

    /// <summary>
    /// ADH 曲线序列 DTO（增强版）
    /// </summary>
    public class ADHCurveSeriesDto
    {
        public string name { get; set; }
        public string longName { get; set; }
        public string unit { get; set; }
        public List<ADHCurvePointDto> points { get; set; } = new();
        public DataQualityInfo dataQuality { get; set; }  // 数据质量信息
        public int PointCount { get; set; }                // 原始点数
    }

    /// <summary>
    /// 数据质量信息
    /// </summary>
    public class DataQualityInfo
    {
        public int OriginalPointCount { get; set; }
        public int DownsampledPointCount { get; set; }
        public double CompressionRatio { get; set; }
        public float StartLength { get; set; }
        public float EndLength { get; set; }
    }

    /// <summary>
    /// 钢卷摘要 DTO
    /// </summary>
    public class CoilSummaryDto
    {
        public string ExCoilId { get; set; }
        public List<string> AvailableMeasurements { get; set; }
        public int TotalMeasurements { get; set; }
        public List<string> CommonMeasurements { get; set; }
        public List<string> RareMeasurements { get; set; }
    }

    /// <summary>
    /// 智能查询请求 DTO
    /// </summary>
    public class IntelligentQueryRequestDto
    {
        public string ExCoilId { get; set; }
        public List<string> MeasurementNames { get; set; }
        public float StartLength { get; set; }
        public float EndLength { get; set; }
        public int? ScreenWidth { get; set; }
        public bool UseCache { get; set; } = true;
    }

    /// <summary>
    /// 智能查询响应 DTO
    /// </summary>
    public class IntelligentQueryResponseDto
    {
        public string ExCoilId { get; set; }
        public float StartLength { get; set; }
        public float EndLength { get; set; }
        public List<ADHCurveSeriesDto> Series { get; set; }
        public QueryPerformanceInfo Performance { get; set; }
    }

    /// <summary>
    /// 查询性能信息
    /// </summary>
    public class QueryPerformanceInfo
    {
        public long ElapsedMilliseconds { get; set; }
        public int CommonCount { get; set; }
        public int RareCount { get; set; }
        public int CacheHitCount { get; set; }
        public int TotalPointsReturned { get; set; }
    }
}