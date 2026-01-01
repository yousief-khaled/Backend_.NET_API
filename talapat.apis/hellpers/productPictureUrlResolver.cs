using AutoMapper;
using AutoMapper.Execution;
using Microsoft.IdentityModel.Tokens;
using talabatDomain.core.models;
using talapat.apis.DTos;

namespace talapat.apis.hellpers
{
    public class productPictureUrlResolver : IValueResolver<product, productToRturnDTO, string>
    {
        private readonly IConfiguration _configuration;

        public productPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string Resolve(product source, productToRturnDTO destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.PictureUrl))
            {
                return $"{_configuration["ApibbaseURl"]}{source.PictureUrl}";
            }
            else return string.Empty;
        }
    }
}
