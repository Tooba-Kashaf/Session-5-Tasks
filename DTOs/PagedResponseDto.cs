using System.Collections.Generic;

namespace ParkingManagement.DTOs
{
    // A reusable wrapper that returns one page of items plus the paging metadata
    // a client needs to navigate (which page, how big, how many total).
    public class PagedResponseDto<T>
    {
        public IEnumerable<T> Items { get; init; }
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public int TotalPages { get; init; }
    }
}