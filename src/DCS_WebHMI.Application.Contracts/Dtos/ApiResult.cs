using System;
using System.Collections.Generic;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class ApiResult<T>
    {
        /// <summary>
        /// 状态：success / error
        /// </summary>
        public string Status { get; set; } = "success";

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; } = "success";

        /// <summary>
        /// 状态码
        /// </summary>
        public int Code { get; set; } = 200;

        /// <summary>
        /// 实际数据
        /// </summary>
        public T Data { get; set; } = default!;
    }
}