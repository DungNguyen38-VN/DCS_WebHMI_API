using System;
using System.Collections.Generic;
using System.Text;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class CoilOptionsRequestBody
    {
        public string? keyword { get; set; } = "";
        public int take { get; set; } = 50;
    }
}
