using System.Collections.Generic;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class PagedRollHistoryResult
    {
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public List<RollDataHistoryDtos> ?Items { get; set; }
    }
    public class PagedDISTURBANCEResult
    {
        public int TotalCount { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }

    public List<DisturbanceDtos> ?Items { get; set; }
}
}