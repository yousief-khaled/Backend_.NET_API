using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace talabatDomain.core.specifications
{
    public class prosuctspacprams
    {
        public string? sort { get; set; }
        public int? brandid { get; set; }
        public int? typeid { get; set; }
        private int pagesize=5;
        public int PageSize
        {
            get { return pagesize; }
            set { pagesize = value>10?10:value; }
        }
        public int pageindex { get; set; } = 1;
        private string? search;
        public string? Search
        {

            get { return search; }
            set { search = value.ToLower(); }
        }
    }
}
