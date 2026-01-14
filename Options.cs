using System;
using System.Collections.Generic;
using Npgsql;

namespace wpfapp
{

    /// <summary>
    /// СТАТИЧЕСКИЙ КЛАСС КОТОРЫЙ СОДЕРЖИТ
    /// МЕТОДЫ ДЛЯ РАБОТЫ С БАЗОЙ ДАННЫХ
    /// </summary>
    
    public static class DbMethods
    {

        /// <summary>
        /// ПОДКЛЮЧАЕМСЯ К ПОСТГРЕССКЛ
        /// </summary>
        private static string connString =
            "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=12345";

       /// <summary>
       /// ПУСТОЙ СПИСОК ОБЪЕКТОВ,СТРОКИ ИЗ ТАБЛИЦЫ CARS
       /// </summary>
       /// <returns> МЕТОД ВОЗВРАЩАЕТ КОЛЛЕКЦИЮ ОБЪЕКТОВ ИЗ БД
       /// SQL ЗАПРОС СЧИТЫВАЕТ ДАННЫЕ ИЗ ТАБЛИЦЫ МАШИН ПОСТРОЧНО
       /// </returns>

        public static List<Car> GetCars()
        {
            var list = new List<Car>();
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "SELECT car_id, model, brand, year_made, price FROM cars ORDER BY car_id", conn);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Car
                {
                    CarId = r.GetInt32(0),
                    Model = r.GetString(1),
                    Brand = r.GetString(2),
                    YearMade = r.GetInt32(3),
                    Price = r.GetDecimal(4)
                });
            }
            return list;
        }


        /// <summary>
        /// ДОБАВЛЯЕМ ОБЪЕКТ АВТОМОБИЛЬ В ТАБЛИЦУ,В ЗАПРОСЕ ПАРАМЕТРЫ @
        /// </summary>
        /// <param name="c"> ОБЪЕКТ В </param>

        public static void AddCar(Car c)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "INSERT INTO cars(model, brand, year_made, price) VALUES(@m,@b,@y,@p)", conn);

            cmd.Parameters.AddWithValue("m", c.Model);
            cmd.Parameters.AddWithValue("b", c.Brand);
            cmd.Parameters.AddWithValue("y", c.YearMade);
            cmd.Parameters.AddWithValue("p", c.Price);

            cmd.ExecuteNonQuery();
        }


        /// <summary>
        /// ОБНОВЛЯЕМ ДАННЫЕ ПОСЛЕ РЕДАКТИРОВАНИЯ
        /// </summary>
        /// <param name="c">ЗНАЧЕНИЕ ОБЪЕКТА ПО SQL ЗАПРОСУ ПЕРЕДАЁМ В ТАБЛИЦУ </param>
        public static void UpdateCar(Car c)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "UPDATE cars SET model=@m, brand=@b, year_made=@y, price=@p WHERE car_id=@id", conn);

            cmd.Parameters.AddWithValue("m", c.Model);
            cmd.Parameters.AddWithValue("b", c.Brand);
            cmd.Parameters.AddWithValue("y", c.YearMade);
            cmd.Parameters.AddWithValue("p", c.Price);
            cmd.Parameters.AddWithValue("id", c.CarId);

            cmd.ExecuteNonQuery();
        }


        /// <summary>
        /// МЕТОД УДАЛЕНИЯ ПО АЙДИ
        /// </summary>
        /// <param name="id"></param>
        public static void DeleteCar(int id)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "DELETE FROM cars WHERE car_id=@id", conn);

            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// ДЛЯ ТАБЛИЦЫ КЛИЕНТОВ
        /// </summary>
        /// <returns></returns>

        public static List<Client> GetClients()
        {
            var list = new List<Client>();
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "SELECT client_id, full_name, phone_numb, email FROM clients ORDER BY client_id", conn);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Client
                {
                    ClientId = r.GetInt32(0),
                    FullName = r.GetString(1),
                    Phone = r.GetString(2),
                    Email = r.GetString(3)
                });
            }
            return list;
        }

        public static void AddClient(Client c)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "INSERT INTO clients(full_name, phone_numb, email) VALUES(@f,@p,@e)", conn);

            cmd.Parameters.AddWithValue("f", c.FullName);
            cmd.Parameters.AddWithValue("p", c.Phone ?? "");
            cmd.Parameters.AddWithValue("e", c.Email ?? "");

            cmd.ExecuteNonQuery();
        }

        public static void UpdateClient(Client c)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "UPDATE clients SET full_name=@f, phone_numb=@p, email=@e WHERE client_id=@id", conn);

            cmd.Parameters.AddWithValue("f", c.FullName);
            cmd.Parameters.AddWithValue("p", c.Phone ?? "");
            cmd.Parameters.AddWithValue("e", c.Email ?? "");
            cmd.Parameters.AddWithValue("id", c.ClientId);

            cmd.ExecuteNonQuery();
        }

        public static void DeleteClient(int id)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "DELETE FROM clients WHERE client_id=@id", conn);

            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

       /// <summary>
       /// ДЛЯ ТАБЛИЦЫ ПОДАРКОВ
       /// </summary>
       /// <returns></returns>

        public static List<Gift> GetGifts()
        {
            var list = new List<Gift>();
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "SELECT gift_id, gift_name, gift_price FROM gifts ORDER BY gift_id", conn);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Gift
                {
                    GiftId = r.GetInt32(0),
                    GiftName = r.GetString(1),
                    GiftPrice = r.GetDecimal(2)
                });
            }
            return list;
        }

        public static void AddGift(Gift g)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "INSERT INTO gifts(gift_name, gift_price) VALUES(@n,@p)", conn);

            cmd.Parameters.AddWithValue("n", g.GiftName);
            cmd.Parameters.AddWithValue("p", g.GiftPrice);

            cmd.ExecuteNonQuery();
        }

        public static void UpdateGift(Gift g)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "UPDATE gifts SET gift_name=@n, gift_price=@p WHERE gift_id=@id", conn);

            cmd.Parameters.AddWithValue("n", g.GiftName);
            cmd.Parameters.AddWithValue("p", g.GiftPrice);
            cmd.Parameters.AddWithValue("id", g.GiftId);

            cmd.ExecuteNonQuery();
        }

        public static void DeleteGift(int id)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "DELETE FROM gifts WHERE gift_id=@id", conn);

            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// ДЛЯ ТАБЛИЦЫ ПРОДАЖ
        /// </summary>
        /// <returns></returns>
        public static List<Sale> GetSales()
        {
            var list = new List<Sale>();
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "SELECT sale_id, car_id, customer_id, sale_date, gift_id, gift_count FROM sales ORDER BY sale_id", conn);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Sale
                {
                    SaleId = r.GetInt32(0),
                    CarId = r.GetInt32(1),
                    ClientId = r.GetInt32(2),
                    SaleDate = r.GetDateTime(3),
                    GiftId = r.IsDBNull(4) ? null : r.GetInt32(4),
                    GiftCount = r.GetInt32(5)
                });
            }
            return list;
        }

        public static void AddSale(Sale s)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "INSERT INTO sales(car_id, customer_id, sale_date, gift_id, gift_count) VALUES(@c,@cl,@d,@gId,@g)", conn);

            cmd.Parameters.AddWithValue("c", s.CarId);
            cmd.Parameters.AddWithValue("cl", s.ClientId);
            cmd.Parameters.AddWithValue("d", s.SaleDate);
            cmd.Parameters.AddWithValue("gId", (object?)s.GiftId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("g", s.GiftCount);

            cmd.ExecuteNonQuery();
        }

        public static void UpdateSale(Sale s)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "UPDATE sales SET car_id=@c, customer_id=@cl, sale_date=@d, gift_id=@gId, gift_count=@g WHERE sale_id=@id", conn);

            cmd.Parameters.AddWithValue("c", s.CarId);
            cmd.Parameters.AddWithValue("cl", s.ClientId);
            cmd.Parameters.AddWithValue("d", s.SaleDate);
            cmd.Parameters.AddWithValue("gId", (object?)s.GiftId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("g", s.GiftCount);
            cmd.Parameters.AddWithValue("id", s.SaleId);

            cmd.ExecuteNonQuery();
        }

        public static void DeleteSale(int id)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "DELETE FROM sales WHERE sale_id=@id", conn);

            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
