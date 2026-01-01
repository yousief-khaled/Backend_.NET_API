using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using talabatDomain.core.interfase;
using talabatDomain.core.models;

namespace talapat.Reposatory
{
    public class kindproduct
    {
        public readonly IgenaricInterfase<product> _product;
        public readonly IgenaricInterfase<ProductBrand> _productbrand;
        public readonly IgenaricInterfase<ProductType> _producttype;

        public kindproduct(IgenaricInterfase<product> product,IgenaricInterfase<ProductBrand>productbrand,IgenaricInterfase<ProductType>producttype)
        {
            _product = product;
           _productbrand = productbrand;
            _producttype = producttype;
        }

    }
}
