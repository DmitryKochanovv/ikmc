using System;

namespace wpfapp    
{
    /// <summary>
    /// КЛАСС ПОДАРОК,КОНСТРУКТОР ПО УМОЛЧАНИЮ,свойства
    /// </summary>
    public class Gift
    {
        public Gift() { }
        public int GiftId { get; set; }

        /// <summary>Название подарка</summary>
        public string GiftName { get; set; }

        /// <summary>Цена подарка</summary>
        public decimal GiftPrice { get; set; }
    }
}
