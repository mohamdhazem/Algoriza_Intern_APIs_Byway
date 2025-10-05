using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Enums;

namespace ByWay.Core.Specifications.CourseSpecifications
{
    public class CourseDashboardSpecParams
    {
        private const int MaxPageSize = 9;  
        private int pageSize = 9;
        public int PageSize
        {
            get { return pageSize; }
            set { pageSize = (value > MaxPageSize) ? MaxPageSize : value; }
        }
        public int PageIndex { get; set; } = 1;

        public int? CategoryId { get; set; }

        public bool? RateSort { get; set; }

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
