using AutoMapper;

namespace WebApiLab.Bll.Dtos;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Dal.Entities.Product, Product>();
        CreateMap<Dal.Entities.Order, Order>();
        CreateMap<Dal.Entities.Category, Category>();
    }
}
