namespace IC.Application.DTOs.User
{
    /// <summary>
    /// Represents the filtering and pagination options for querying users, including search terms, page number, page size, and whether to include inactive users.
    /// </summary>
    public class UserQueryFilter
    {
        public const int DEFAULT_PAGE_SIZE = 25;
        public const int MAX_PAGE_SIZE = 100;

        /// <summary>
        /// The page number for pagination. Defaults to 1.
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// The number of items per page for pagination. Defaults to <c>DEFAULT_PAGE_SIZE</c>.
        /// </summary>
        public int PageSize { get; set; } = DEFAULT_PAGE_SIZE;

        /// <summary>
        /// Matches against <c>Email</c> and <c>DisplayName</c>. Null or blank returns every row.
        /// </summary>
        public string Search { get; set; }

        /// <summary>
        /// When false (the default), soft-deleted users are excluded.
        /// When true, inactive users are included in the query results.
        /// </summary>
        public bool IncludeInactive { get; set; }
    }
}
