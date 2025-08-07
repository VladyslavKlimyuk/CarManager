using System.ComponentModel.DataAnnotations;

namespace CarManager.Domain.Enums
{
    public enum FuelType
    {
        [Display(Name = "Тип топлива не указан")]
        None = 0,

        [Display(Name = "Бензин")]
        Petrol = 1,

        [Display(Name = "Дизель")]
        Diesel = 2,

        [Display(Name = "Электричество")]
        Electric = 3,

        [Display(Name = "Гибрид")]
        Hybrid = 4,

        [Display(Name = "Водород")]
        Hydrogen = 5,

        [Display(Name = "Сжиженный нефтяной газ (LPG)")]
        LPG = 6,

        [Display(Name = "Сжатый природный газ (CNG)")]
        CNG = 7,

        [Display(Name = "Биотопливо")]
        Biofuel = 8,

        [Display(Name = "Другой тип топлива")]
        Other = 9
    }
}
