using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebHMI.API.Charts.Models
{
    public class ChartDataNotFoundException : Exception
    {
        public ChartDataNotFoundException(string message) : base(message)
        {
        }
    }
}
