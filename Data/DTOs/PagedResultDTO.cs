namespace WWI.WebAPI.Data.DTOs
{
    /// <summary>
    /// A single page of results plus the paging information the UI needs
    /// for Next/Previous buttons and the total count (US1, AC6).
    /// </summary>
    /// <typeparam name="T">The DTO type in the page.</typeparam>
    public class PagedResultDTO<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasPrevious => Page > 1;
        public bool HasNext => Page < TotalPages;

        /// <summary>
        /// Message shown when the page is empty (US1, AC5 and AC7). Null when there are results.
        /// </summary>
        public string? Message { get; set; }
    }
}
