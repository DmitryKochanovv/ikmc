using System;

namespace wpfapp   
{
    /// <summary>
    /// Класс для таблицы Clients,конструктор по умолчанию и свойства
    /// </summary>
    public class Client
    {
        public Client() { }
        public int ClientId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
