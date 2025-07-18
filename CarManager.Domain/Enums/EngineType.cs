namespace CarManager.Domain.Enums
{
    public enum EngineType
    {
        None = 0, // Двигатель не указан
        Petrol = 1, // Бензиновый двигатель
        Diesel = 2, // Дизельный двигатель
        Electric = 3, // Электрический двигатель
        Hybrid = 4, // Гибридный двигатель
        Hydrogen = 5, // Водородный двигатель
        LPG = 6, // Сжиженный нефтяной газ (LPG)
        CNG = 7, // Сжатый природный газ (CNG)
        Biofuel = 8, // Биотопливо
        Other = 9 // Другой тип двигателя
    }
}
