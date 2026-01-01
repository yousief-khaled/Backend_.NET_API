using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using talabatDomain.core.interfase;
using talabatDomain.core.models;
using talabatDomain.core.specifications;
using talapat.apis.DTos;
using talapat.apis.Erors;
using talapat.apis.hellpers;
using talapat.Reposatory;

namespace talapat.apis.Controllers
{

    public class productController : AibasecontrollerController
    {
       // private readonly IgenaricInterfase<product> _productrep;
        //private readonly IgenaricInterfase<ProductType> _producttype;
        private readonly kindproduct _kind;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public productController(kindproduct kind,IMapper mapper,IConfiguration configuration)
        {
         
            _kind = kind;
            _mapper = mapper;
            _configuration = configuration;
        }


        //gett  all  product  with sorting and filtring and pagenation 
        [Authorize(AuthenticationSchemes =JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        //IReadOnlyList<productToRturnDTO>
        public async Task<ActionResult<pagenation<productToRturnDTO>>> getproducts([FromQuery]prosuctspacprams paramss)
        {
            var spac = new basespecifecation<product>();
            spac.includes.Add(p => p.ProductType);
            spac.includes.Add(p => p.ProductBrand);
            if (paramss.sort is not null)
            {
                if (!string.IsNullOrEmpty(paramss.sort))
                {
                    switch (paramss.sort)
                    {
                        case "PriceAsc":
                            spac.orderby = (p => p.Price);
                            break;
                        case "PriceDesc":
                            spac.orderbydesc = (p => p.Price);
                            break;
                        default:
                            spac.orderby = (p => p.Name);
                            break;
                    }

                }
            }
            if(paramss.Search is not null)
            {
                spac.critreia=(p=>p.Name.ToLower().Contains(paramss.Search));
            }
            if(paramss.brandid is not null && paramss.typeid is not null )
            {
                spac.critreia = (p => (p.ProductBrandId == paramss.brandid) && (p.ProductTypeId == paramss.typeid));
            }
            else if (paramss.brandid is not null)
            {
                spac.critreia = (p => p.ProductBrandId == paramss.brandid);
            }
            else if (paramss.typeid is not null)
            {
                spac.critreia = (p => p.ProductTypeId == paramss.  typeid);
            }
            //skip and take
            //products=100
            //pagesize =10
            //pageindex=5
            //skip=>40= 10*4
            //take 10
            spac.applaypagnation(paramss.PageSize*(paramss.pageindex-1),paramss.PageSize);
            var spac2 = new basespecifecation<product>()
            {
                critreia=spac.critreia,
                includes=spac.includes,
                orderby=spac.orderby,
                orderbydesc=spac.orderbydesc,
                ispagnationenable=false,
                take=0,
                skip=0,
            };
            var count = await _kind._product.Getcountwithspacasync(spac2);
            var products = await _kind._product.getallwithspecifasync(spac); //with specification pattern with pagenation 
            //var productss = await _productrep.getallAsync();
            //OkObjectResult result = new OkObjectResult(products);
          var outt = _mapper.Map<IReadOnlyList<product>,IReadOnlyList<productToRturnDTO>>(products);

            var returnedpagenation = new pagenation<productToRturnDTO>()
            { 
                pageindex = paramss.pageindex,
                pagesize=paramss.PageSize,
                count=count,
                data = outt
                
            };
            return Ok(returnedpagenation);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(productToRturnDTO),200)]
        [ProducesResponseType(typeof(APiResponse),404)]
        public async Task<ActionResult<productToRturnDTO>> getproduct(int id )
        {
            var spac = new basespecifecation<product>((p=>p.Id==id));
            spac.includes.Add(p => p.ProductBrand);
            spac.includes.Add(p => p.ProductType);
            var product = await _kind._product.Getbyidwithspecasync(spac);
            if (product is null) return NotFound(new APiResponse(404));
            // var product = await _productrep.getbyidAsync(id);
            //var outt = new productToRturnDTO()
            //{
            //    Id = product.Id,
            //    Name = product.Name,
            //    Description = product.Description,
            //    PictureUrl = $"{_configuration["ApibbaseURl"]}{product.PictureUrl}",
            //    Price = product.Price,
            //    ProductBrand = product.ProductBrand.Name,
            //    ProductType = product.ProductType.Name
            //};
            var outt = _mapper.Map<product, productToRturnDTO>(product);
            return Ok(outt) ;
        }
        //get all typees 
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<ProductType>>> getTypes()
        {
            var type = await _kind._producttype.getallAsync();

            return Ok(type);
        }
        
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> getproductbrand()
        {
            var  brand = await _kind._productbrand.getallAsync();
            return Ok(brand);
        }

    }
}
