using AutoMapper;
using E_Com.Core.DTO;
using E_Com.Core.Entities.Product;

namespace E_Com.API.Mapping
{
    public class ProductMapping:Profile
    {
        public ProductMapping()
        {
            CreateMap<Product, ProductDTO>().
            ForMember(x=>x.CategoryName,op=>op.MapFrom(src => src.Category.Name)).
            ReverseMap();

            CreateMap<Photo,PhotoDTO>().ReverseMap();
            CreateMap<AddProductDTO,Product>()
                .ForMember(m=>m.Photos,op=>op.Ignore())
                .ReverseMap();

            CreateMap<UpdateCategoryDTO, Product>()
                .ForMember(m => m.Photos, op => op.Ignore())
                .ReverseMap();
        }
    }
}
