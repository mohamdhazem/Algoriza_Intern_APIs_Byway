using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Enums;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CourseSpecifications
{
    public class CourseForUserSpecParams
    {
        private const int MaxPageSize = 9;
        private int pageSize = 9;
        public int PageSize
        {
            get { return pageSize; }
            set { pageSize = (value > MaxPageSize) ? MaxPageSize : value; }
        }
        public int PageIndex { get; set; } = 1;
        public double? Rate { get; set; }
        public int? MinLecturesNumber { get; set; }
        public int? MaxLecturesNumber { get; set; }
        public int? MinPrice { get; set; }
        public int? MaxPrice { get; set; }
        public List<int>? CategoriesIds { get; set; }
        public SortingTypes? SortType { get; set; }

        private string? search;

        public string? Search
        {
            get { return search; }
            set
            {
                search = value?.ToLower();
            }

        }
    }
}
