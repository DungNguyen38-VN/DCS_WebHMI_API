

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DCS_WebHMI.pdf
{

    public interface IPdfReportService
    {
        Task<byte[]> GeneratePdfAsync(DateTime start, DateTime end);
    }

}
