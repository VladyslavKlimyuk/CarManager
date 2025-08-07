using System.ComponentModel.DataAnnotations;

namespace CarManager.Domain.Enums
{
    public enum BodyType
    {
        [Display(Name = "Тип кузова не указан")]
        None = 0,

        [Display(Name = "Седан")]
        Sedan = 1,

        [Display(Name = "Хэтчбек")]
        Hatchback = 2,

        [Display(Name = "Купе")]
        Coupe = 3,

        [Display(Name = "Кабриолет")]
        Convertible = 4,

        [Display(Name = "Внедорожник")]
        SUV = 5,

        [Display(Name = "Минивэн")]
        Minivan = 6,

        [Display(Name = "Пикап")]
        Pickup = 7,

        [Display(Name = "Универсал")]
        StationWagon = 8,

        [Display(Name = "Кроссовер")]
        Crossover = 9,

        [Display(Name = "Родстер")]
        Roadster = 10,

        [Display(Name = "Микроавтомобиль")]
        Microcar = 11,

        [Display(Name = "Фургон")]
        Van = 12,

        [Display(Name = "Лимузин")]
        Limousine = 13,

        [Display(Name = "Спортивный автомобиль")]
        SportsCar = 14,

        [Display(Name = "Классический автомобиль")]
        ClassicCar = 15,

        [Display(Name = "Внедорожный автомобиль")]
        OffRoad = 16,

        [Display(Name = "Электрический автомобиль")]
        ElectricCar = 17,

        [Display(Name = "Гибридный автомобиль")]
        HybridCar = 18,

        [Display(Name = "Роскошный автомобиль")]
        LuxuryCar = 19,

        [Display(Name = "Суперкар")]
        Supercar = 20,

        [Display(Name = "Микроавтобус")]
        Microvan = 21,
        
        [Display(Name = "Компактный автомобиль")]
        CompactCar = 22,

        [Display(Name = "Полноразмерный автомобиль")]
        FullSizeCar = 23,

        [Display(Name = "Другой тип кузова")]
        Other = 24
    }
}
