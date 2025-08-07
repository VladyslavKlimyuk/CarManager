using System.ComponentModel.DataAnnotations;

namespace CarManager.Domain.Enums
{
    public enum EngineType
    {
        [Display(Name = "Тип двигателя не указан")]
        None = 0,

        [Display(Name = "Бензиновый двигатель")]
        Petrol = 1,

        [Display(Name = "Дизельный двигатель")]
        Diesel = 2,

        [Display(Name = "Электрический двигатель")]
        Electric = 3,

        [Display(Name = "Гибридный двигатель")]
        Hybrid = 4,

        [Display(Name = "Водородный двигатель")]
        Hydrogen = 5,

        [Display(Name = "Сжиженный нефтяной газ (LPG)")]
        LPG = 6,

        [Display(Name = "Сжатый природный газ (CNG)")]
        CNG = 7,

        [Display(Name = "Биотопливо")]
        Biofuel = 8,

        [Display(Name = "Другой тип двигателя")]
        Other = 9
    }
}
