using System.Collections.Generic;


namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class MeasurementOptionDto
    {
        public int reqId { get; set; }
        public string MVName { get; set; }
        public string? longMVName { get; set; }
        public int locationCode { get; set; }
        public bool isActive { get; set; }
        public int index { get; set; }
        public bool isSelected { get; set; }
        public string? unit { get; set; }
        public string priority { get; set; }        // 优先级
        public bool isCommonlyUsed { get; set; }    // 是否常用
    }


}