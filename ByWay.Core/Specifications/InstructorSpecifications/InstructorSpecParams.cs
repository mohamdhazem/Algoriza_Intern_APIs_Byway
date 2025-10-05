using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Enums;

namespace ByWay.Core.Specifications.InstructorSpecifications
{
    public class InstructorSpecParams
    {
        private const int MaxPageSize = 10;  // Default page size
        private int pageSize = 7;
        public int PageSize
        {
            get { return pageSize; }
            set { pageSize = (value > MaxPageSize) ? MaxPageSize : value; }
        }
        public int PageIndex { get; set; } = 1;

        public JobTitle? JobTitle { get; set; }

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
