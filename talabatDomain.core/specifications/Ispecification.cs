using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using talabatDomain.core.models;

namespace talabatDomain.core.specifications
{
    public interface Ispecification <T> where T : baseclass
    {
        //_Dpcontextt.products.Include(x => x.ProductType).Include(x => x.ProductBrand).Where(t=>t.Id==id)

        //built in deleget  1- func 2-predict 3- action 

        //sign for where condation [Where(t=>t.Id==id)] //labda expration 
        public Expression<Func<T,bool>> critreia  { get; set; } //b5zn lmbbda expretion 

        //sign for property list of include Include(x => x.ProductType).Include(x => x.ProductBrand)
        public List<Expression<Func<T,object>>> includes { get; set; }
        //prop order by [Orderby(p=p.name)]
        public  Expression<Func<T,object>> orderby { get; set; }
        //prop orderby descinding [orderbyDesc(p.p.name)]
        public Expression<Func<T,object>> orderbydesc { get; set; }
        //prop for take 
        public int take { get; set; }
        //prop for skip pagnation
        public int skip { get; set; }

        public bool ispagnationenable { get; set; }


    }
}
