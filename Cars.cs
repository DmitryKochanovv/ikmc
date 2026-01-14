using System;

namespace wpfapp    
{
    /// <summary>
    /// класс автомобиль связан с  таблицей Cars  ,конструктор по умолчанию,свойста
    /// </summary>
    public class Car
    {

        public Car() { }
        /// <summary>
        /// АЙДИ АВТОМОБИЛЯ
        /// </summary>
        public int CarId { get; set; }

        /// <summary>МОДЕЛЬ</summary>
        public string Model { get; set; }

        /// <summary>МАРКА</summary>
        public string Brand { get; set; }

        /// <summary>ГОД ВЫПУСКА</summary>
        public int YearMade { get; set; }

        /// <summary>Цена</summary>
        public decimal Price { get; set; }
    }
}
