using AutoMapper;

namespace WebApiLab.Bll.Dtos;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Dal.Entities.Product, Dtos.Product>().ReverseMap();
        CreateMap<Dtos.NewProductRequest, Dal.Entities.Product>();
        CreateMap<Dal.Entities.Order, Dtos.Order>().ReverseMap();
        CreateMap<Dal.Entities.Category, Dtos.Category>().ReverseMap();
    }
}
