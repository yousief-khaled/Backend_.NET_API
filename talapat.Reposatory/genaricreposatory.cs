 using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using talabatDomain.core.interfase;
using talabatDomain.core.models;
using talabatDomain.core.specifications;
using talapat.Reposatory.Data;

namespace talapat.Reposatory
{
    public class genaricreposatory<T> : IgenaricInterfase<T> where T : baseclass
    {
        private readonly Dpcontextt _Dpcontextt;
        public genaricreposatory(Dpcontextt dpcontextt) {
            _Dpcontextt = dpcontextt;
        }


        #region without specification pattern
        public async Task<IReadOnlyList<T>> getallAsync()
        {
            //if (typeof(T) == typeof(product))
            //{
            //    return (IReadOnlyList<T>) await _Dpcontextt.products.Include(x=>x.ProductBrand).Include(x=>x.ProductType).ToListAsync(); //egarlouding 
            //}
           

            return await _Dpcontextt.Set<T>().ToListAsync();
        }

        public async Task<T> getbyidAsync(int id)
        {   if(typeof(T)==typeof(product))
            {
                var result = await _Dpcontextt.products.Include(x => x.ProductType).Include(x => x.ProductBrand).Where(t=>t.Id==id).FirstOrDefaultAsync();
                return result as T;
            }
            // return await _Dpcontextt.Set<T>().Where(t => t.Id == id).FirstOrDefaultAsync();
            return await _Dpcontextt.Set<T>().FindAsync(id);
        }

      
        #endregion


        #region with specification pattern as dynamic 

        public async Task<IReadOnlyList<T>> getallwithspecifasync(Ispecification<T> spec)
        {
            return await getquaryy(spec).ToListAsync();
        }
        public async Task<T> Getbyidwithspecasync(Ispecification<T> spec)
        {
            return await getquaryy(spec).FirstOrDefaultAsync();
        }
        #endregion
        private IQueryable<T> getquaryy(Ispecification<T> spec)     //iquerable     = btshyl ay gz2 mn linq ow code 3mtn  
        {
            return specificationevaluater<T>.getquary(_Dpcontextt.Set<T>(), spec);
        }

        public Task<int> Getcountwithspacasync(Ispecification<T> spec) //get count 
        {
           return getquaryy(spec).CountAsync();
        }
    }
}
