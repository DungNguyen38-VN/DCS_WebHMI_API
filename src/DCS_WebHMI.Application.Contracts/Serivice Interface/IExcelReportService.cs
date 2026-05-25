using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DCS_WebHMI.Excel
{

    public interface IExcelReportService
    {
        Task<byte[]> GenerateExcelAsync(DateTime start, DateTime end);
    }

}
