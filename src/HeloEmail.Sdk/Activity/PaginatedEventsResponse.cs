using System.Collections.Generic;

namespace HeloEmail.Sdk.Activity
{
    public class PaginatedEventsResponse
    {
        /// <summary>
        /// Pagination cursor for the next page; absent when there are no more results.
        /// </summary>
        public string Cursor { get; set; }

        /// <summary>
        /// Deprecated, use `cursor`. Only present so older clients can detect a next page.
        /// </summary>
        public long? After { get; set; }
        public double TotalCount { get; set; }
        public List<ActivityEvent> Results { get; set; }
    }
}
