using System.ComponentModel.DataAnnotations;
using CarManager.Domain.Enums;

namespace CarManager.API.Models.Car
{
    public class CarViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Марка обязательна.")]
        [StringLength(20, ErrorMessage = "Максимум 20 символов.")]
        public string Brand { get; set; } = null!;

        [Required(ErrorMessage = "Модель обязательна.")]
        [StringLength(20, ErrorMessage = "Максимум 20 символов.")]
        public string Model { get; set; } = null!;

        [Range(1900, 2025, ErrorMessage = "Год должен быть в границах от 1900 до 2025.")]
        public int Year { get; set; }

        [Range(0, 10000000, ErrorMessage = "Цена должна быть неотрицательной.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Цвет обязательный.")]
        [StringLength(30)]
        public string Color { get; set; } = null!;

        [Required(ErrorMessage = "Номерной знак обязательный.")]
        [Display(Name = "Номерной знак")]
        [StringLength(8)]
        public string LicensePlate { get; set; } = null!;

        [StringLength(1000, ErrorMessage = "Описание слишком длинное.")]
        public string Description { get; set; } = null!;

        [Display(Name = "Фото автомобиля")]
        [Url(ErrorMessage = "Некорректная ссылка на фото автомобиля.")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Фото автомобиля")]
        public IFormFile? ImageFile { get; set; }

        [Range(0, 1000000, ErrorMessage = "Пробег должен быть неотрицательным.")]
        public int Mileage { get; set; }

        [Required(ErrorMessage = "Состояние автомобиля обязательное.")]
        [StringLength(100)]
        public string Condition { get; set; } = null!;

        [Display(Name = "VIN-код")]
        [StringLength(17, MinimumLength = 11, ErrorMessage = "VIN-код должен состоять от 11 до 17 символов.")]
        public string? VIN { get; set; }

        [Required(ErrorMessage = "Тип двигателя обязательный.")]
        [Display(Name = "Тип двигателя")]
        public EngineType EngineType { get; set; }

        [Required(ErrorMessage = "Тип коробки передач обязателен.")]
        [Display(Name = "Тип коробки передач")]
        public TransmissionType TransmissionType { get; set; }

        [Required(ErrorMessage = "Тип топлива обязателен.")]
        [Display(Name = "Тип топлива")]
        public FuelType FuelType { get; set; }

        [Required(ErrorMessage = "Тип кузова обязателен.")]
        [Display(Name = "Тип кузова")]
        public BodyType BodyType { get; set; }

        [ScaffoldColumn(false)]
        public string? OwnerId { get; set; }

        [ScaffoldColumn(false)]
        public string? BuyerId { get; set; }

        [ScaffoldColumn(false)]
        public bool IsSold { get; set; }

        [ScaffoldColumn(false)]
        public DateTime? SoldAt { get; set; }

        [ScaffoldColumn(false)]
        public DateTime CreatedAt { get; set; }

        [ScaffoldColumn(false)]
        public DateTime LastUpdatedAt { get; set; }
    }
}
