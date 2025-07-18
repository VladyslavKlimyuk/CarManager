namespace CarManager.Domain.Enums
{
    public enum TransmissionType
    {
        None = 0, // Трансмиссия не указана
        Manual = 1, // Механическая трансмиссия
        Automatic = 2, // Автоматическая трансмиссия
        SemiAutomatic = 3, // Полуавтоматическая трансмиссия
        CVT = 4, // Бесступенчатая трансмиссия (CVT)
        DualClutch = 5, // Двухсцепная трансмиссия
        Tiptronic = 6, // Трансмиссия Tiptronic
        Sequential = 7, // Последовательная трансмиссия
        Electric = 8, // Электрическая трансмиссия
        Hybrid = 9, // Гибридная трансмиссия
        Other = 10 // Другой тип трансмиссии
    }
}
