using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace talabatDomain.core.models
{
    public class customerbackt
    {
        public string Id { get; set; }
        public List<bascktitem> Items { get; set; }

        public customerbackt(string id)
        {
            Id = id;
            Items = new List<bascktitem>();
        }
    }
}
