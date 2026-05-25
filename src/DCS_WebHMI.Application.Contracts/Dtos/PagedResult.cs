using System.Collections.Generic;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class PagedResult<T>
    {
        public int totalCount { get; set; }
        public int pageIndex { get; set; }
        public int pageSize { get; set; }
        public IList<T> items { get; set; }
    }
}
