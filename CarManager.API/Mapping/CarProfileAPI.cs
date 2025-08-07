using AutoMapper;
using CarManager.API.Models.Car;
using CarManager.Application.DTOs;

namespace CarManager.API.Mapping
{
    public class CarProfileAPI : Profile
    {
        public CarProfileAPI()
        {
            CreateMap<CarDto, CarViewModel>().ReverseMap();
        }
    }
}
