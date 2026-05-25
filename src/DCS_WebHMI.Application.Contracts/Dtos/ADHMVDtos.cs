using System;
using System.Collections.Generic;
using System.Text;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class ADHMVDtos
    {
        public float meas { get; set; }   // 测量值
        public DateTime time { get; set; }     // 时间戳
        public float length { get; set; }  // 长度位置

        public override string ToString()
        {
            return $"Time={time}, Length={length:F3},Meas={meas:F3}";
        }
    }
}
