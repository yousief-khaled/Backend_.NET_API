using AutoMapper;
using talabatDomain.core.models;
using talapat.apis.DTos;

namespace talapat.apis.hellpers
{
    public class mappingProfiles: Profile
    {
        public mappingProfiles()
        {
            CreateMap<product,productToRturnDTO> ().ForMember(d=>d.ProductBrand,o=>o.MapFrom(s=>s.ProductBrand.Name))
                .ForMember(d=>d.ProductType,o=>o.MapFrom(s=>s.ProductType.Name))
                .ForMember(d=>d.PictureUrl,o=>o.MapFrom<productPictureUrlResolver>());

        }
    }
}
