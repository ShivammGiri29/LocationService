using AutoMapper;
using Location_Management_Service.DTOs;
using Location_Management_Service.Models;

namespace Location_Management_Service.Mapper
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<BranchDto, Branch>().ReverseMap();
            CreateMap<Branch, FetchBranchDto>()
                .ForMember(dest => dest.Cityname,
                           opt => opt.MapFrom(src => src.City.Name));
        }
    }
}
