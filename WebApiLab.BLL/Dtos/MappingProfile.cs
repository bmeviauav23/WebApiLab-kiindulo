using AutoMapper;

namespace WebApiLab.Bll.Dtos;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Dal.Entities.Product, Product>().ReverseMap();
        CreateMap<Dal.Entities.Order, Order>().ReverseMap();
        CreateMap<Dal.Entities.Category, Category>().ReverseMap();
    }
}
