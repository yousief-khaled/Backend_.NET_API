using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using talabatDomain.core.models;
using talabatDomain.core.specifications;

namespace talabatDomain.core.interfase
{
    public  interface IgenaricInterfase<T> where T : baseclass
    {

        #region without specifications
        //getall

        Task<IReadOnlyList<T>> getallAsync();
        Task<T> getbyidAsync(int id);

        //getby id
        #endregion
        #region with spcifications
        Task<IReadOnlyList<T>> getallwithspecifasync(Ispecification<T> spec);
        Task<T> Getbyidwithspecasync(Ispecification<T>spec);
        Task<int> Getcountwithspacasync(Ispecification<T> spec);
        #endregion
    }
}
