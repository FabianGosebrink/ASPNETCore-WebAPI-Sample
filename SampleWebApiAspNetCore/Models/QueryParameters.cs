using System.ComponentModel.DataAnnotations;

namespace SampleWebApiAspNetCore.Models
{
    public class QueryParameters
    {
        private const int maxPageCount = 50;

        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        private int _pageCount = maxPageCount;

        [Range(1, maxPageCount)]
        public int PageCount
        {
            get { return _pageCount; }
            set { _pageCount = (value > maxPageCount) ? maxPageCount : value; }
        }

        public string? Query { get; set; } = "";

        public string OrderBy { get; set; } = "Name";
    }
}
