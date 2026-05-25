using System.Collections.Generic;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class CurveSeriesDto
    {
        public int reqId { get; set; }
        public string MVname { get; set; }
        public string? longMVname { get; set; }
        public int index { get; set; }
        public string? unit { get; set; }
        public int startRecId { get; set; }
        public int endRecId { get; set; }
        public int totalPointCount { get; set; }
        public List<CurvePointDto> points { get; set; } = new();
        public DataQualityInfo DataQuality { get; set; }  // 数据质量信息
    }

    //public class ADHCurveSeriesDto
    //{
    //    public int reqId { get; set; }
    //    public string MVname { get; set; }
    //    public string? longMVname { get; set; }
    //    public int index { get; set; }
    //    public string? unit { get; set; }
    //    public int startRecId { get; set; }
    //    public int endRecId { get; set; }
    //    public int totalPointCount { get; set; }
    //    public List<ADHCurvePointDto> points { get; set; } = new();
    //    public DataQualityInfo DataQuality { get; set; }  // 数据质量信息
    //}

}