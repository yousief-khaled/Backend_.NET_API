using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace talabatDomain.core.models.identity
{
    public class address
    {
        public int id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public  string city  { get; set; }
        public string street { get; set; }
        public string country { get; set; }
        public string appuserid { get; set; }
        public appuser user { get; set; }
    }
}
