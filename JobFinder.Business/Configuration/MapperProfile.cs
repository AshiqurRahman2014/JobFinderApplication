using AutoMapper;
using JobFinder.Entities.Admininstation.DTOs.Request;
using JobFinder.Entities.Admininstation.DTOs.Respons;
using JobFinder.Entities.Admininstation.Models;
namespace JobFinder.Business.Configuration
{
    public class MapperProfile : Profile
    {
        public MapperProfile() {

            CreateMap<RegisterViewModel, DbUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email.Split('@')[0]))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => BCrypt.Net.BCrypt.HashPassword(src.Password)));

            CreateMap<DbUser, RegisterRespons>();
        }
    }
}
