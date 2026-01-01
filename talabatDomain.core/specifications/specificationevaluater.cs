using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using talabatDomain.core.models;

namespace talabatDomain.core.specifications
{
    public static class specificationevaluater<T> where T : baseclass
    {
        //fun to build quary 
        //_Dpcontextt.products.Include(x => x.ProductType).Include(x => x.ProductBrand).Where(t=>t.Id==id)

        public static IQueryable<T> getquary(IQueryable<T> inputquary,Ispecification<T> spes)
        {
            var quary = inputquary; //_Dpcontextt.set<T> //entry point 
            if (spes.critreia is not null)
            {
                quary = quary.Where(spes.critreia); // condation 
            
            }
            quary = spes.includes.Aggregate(quary, (CurrentQuery, IncludeExpration) => CurrentQuery.Include(IncludeExpration)); //includes 
            if(spes.orderby is not null)
            {
               quary= quary.OrderBy(spes.orderby);
            }
            if(spes.orderbydesc is not null)
            {
              quary=  quary.OrderByDescending(spes.orderbydesc);
            }
            if(spes.ispagnationenable==true)
            {
                quary=quary.Skip(spes.skip).Take(spes.take);
            }

            return quary;
        }
    }
}
