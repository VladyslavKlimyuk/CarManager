namespace CarManager.Domain.Enums
{
    public enum FuelType
    {
        None = 0, // Топливо не указано
        Petrol = 1, // Бензин
        Diesel = 2, // Дизель
        Electric = 3, // Электричество
        Hybrid = 4, // Гибрид
        Hydrogen = 5, // Водород
        LPG = 6, // Сжиженный нефтяной газ (LPG)
        CNG = 7, // Сжатый природный газ (CNG)
        Biofuel = 8, // Биотопливо
        Other = 9 // Другой тип топлива
    }
}
