using System;

namespace wpfapp    
{
    /// <summary>
    /// Класс для таблицы Sales,кКОНСТРУКТОР ПО УМОЛЧАНИЮ
    /// </summary>
    public class Sale
    {

        public Sale() { }  
        public int SaleId { get; set; }
        public int CarId { get; set; }
        public int ClientId { get; set; }
        public DateTime SaleDate { get; set; }
        public int? GiftId { get; set; }
        public int GiftCount { get; set; }
    }
}
