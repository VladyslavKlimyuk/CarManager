using System.ComponentModel.DataAnnotations;

namespace CarManager.Domain.Enums
{
    public enum TransmissionType
    {
        [Display(Name = "Тип трансмиссии не указан")]
        None = 0,

        [Display(Name = "Механическая трансмиссия")]
        Manual = 1,

        [Display(Name = "Автоматическая трансмиссия")]
        Automatic = 2,

        [Display(Name = "Полуавтоматическая трансмиссия")]
        SemiAutomatic = 3,

        [Display(Name = "Бесступенчатая трансмиссия (CVT)")]
        CVT = 4,

        [Display(Name = "Двухсцепная трансмиссия")]
        DualClutch = 5,

        [Display(Name = "Трансмиссия Tiptronic")]
        Tiptronic = 6,

        [Display(Name = "Последовательная трансмиссия")]
        Sequential = 7,

        [Display(Name = "Электрическая трансмиссия")]
        Electric = 8,

        [Display(Name = "Гибридная трансмиссия")]
        Hybrid = 9,

        [Display(Name = "Другой тип трансмиссии")]
        Other = 10
    }
}
