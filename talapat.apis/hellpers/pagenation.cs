using talabatDomain.core.models;

namespace talapat.apis.hellpers
{
    public class pagenation<T> 
    {
        public int pagesize { get; set; }
        public int pageindex { get; set;}
        public int count  { get; set; }
        public IReadOnlyList<T> data { get; set; }
    }
}
