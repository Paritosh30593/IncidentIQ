using System;
using System.Collections.Generic;

namespace IC.Application.DTOs.Common
{
    /// <summary>
    /// Represents a paged result set, containing a subset of items along with paging metadata such as the current page, page size, total count, and total pages.
    /// </summary>
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; set; } = [];

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
    }
}
