using Microsoft.AspNetCore.Mvc;
using talabatDomain.core.interfase;
using talapat.apis.Erors;
using talapat.apis.hellpers;
using talapat.Reposatory;

namespace talapat.apis.Extension
{
    public  static class Applicationservses
    {
        public static  IServiceCollection AddApplicationservices(this IServiceCollection services )
        {
            //builder.Services.AddScoped<IgenaricInterfase<product>, genaricreposatory<product>>();
            //builder.Services.AddScoped<IgenaricInterfase<ProductType>, genaricreposatory<ProductType>>();
            //builder.Services.AddScoped<IgenaricInterfase<ProductBrand>, genaricreposatory<ProductBrand>>();
            services.AddScoped(typeof(IgenaricInterfase<>), typeof(genaricreposatory<>));
            //builder.Services.AddAutoMapper(m=>m.AddProfile(new mappingProfiles()));
            services.AddAutoMapper(typeof(mappingProfiles));
            services.Configure<ApiBehaviorOptions>(Options =>

            Options.InvalidModelStateResponseFactory = (ActionContext) =>
            {

                var erors = ActionContext.ModelState.Where(p => p.Value.Errors.Count > 0)
                                                    .SelectMany(p => p.Value.Errors)
                                                    .Select(e => e.ErrorMessage)
                                                    .ToArray();
                var validationerorresponse = new apivaledationeError()
                {
                    Errors = erors
                };
                return new BadRequestObjectResult(validationerorresponse);
            });
            services.AddScoped(typeof(kindproduct));
            services.AddScoped<IBacktreposatoryinterface, genaricbascktreposatory>();
            return services;

        }
    }
}
