using AutoMapper;
using CarManager.Application.DTOs;
using CarManager.Domain.Entities;

namespace CarManager.Application.Mapping
{
    public class CarProfile : Profile
    {
        public CarProfile()
        {
            CreateMap<CarDto, Car>().ReverseMap();
        }
    }
}
