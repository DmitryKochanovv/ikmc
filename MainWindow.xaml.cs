using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace wpfapp
{
    public partial class MainWindow : Window
    {
        /// <summary>
        /// КОНСТРУКТОР ОКНА
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// АВТОМОБИЛИ,ПАРАМЕТРЫ ОБЪЕКТ НАЖАЛ ПРИ КЛИКЕ И ЧТО ПРОИЗОЙДЁТ Е,ВЫЗОВ МЕТОДА ГЕТКАРС
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void LoadCars_Click(object sender, RoutedEventArgs e)
        {
            dgMain.ItemsSource = DbMethods.GetCars();
        }



        /// <summary>
        /// МЕТОД ПРИ НАЖАТИИ НА КНОПКУ СОЗДАЁТ НОВЫЙ ОБЪЕКТ ,ДОБАВЛЯЕТ В БАЗУ.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AddCar_Click(object sender, RoutedEventArgs e)
        {
            var car = new Car
            {
                Model = "Новое авто",
                Brand = "Марка",
                YearMade = 2024,
                Price = 1000000
            };

            DbMethods.AddCar(car);
            LoadCars_Click(null, null);
        }


        /// <summary>
        /// МЕТОД УДАЛЕНИЯ ОБЪЕКТА  
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DeleteCar_Click(object sender, RoutedEventArgs e)
        {
            if (dgMain.SelectedItem is not Car car)
                return;

            DbMethods.DeleteCar(car.CarId);
            LoadCars_Click(null, null);
        }

        /// <summary>
        /// КЛИЕНТЫ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LoadClients_Click(object sender, RoutedEventArgs e)
        {
            dgMain.ItemsSource = DbMethods.GetClients();
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var client = new Client
            {
                FullName = "Новый клиент",
                Phone = "000",
                Email = "mail@mail.com"
            };

            DbMethods.AddClient(client);
            LoadClients_Click(null, null);
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            if (dgMain.SelectedItem is not Client client)
                return;

            DbMethods.DeleteClient(client.ClientId);
            LoadClients_Click(null, null);
        }

        /// <summary>
        /// ПОДАРКИ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LoadGifts_Click(object sender, RoutedEventArgs e)
        {
            dgMain.ItemsSource = DbMethods.GetGifts();
        }

        private void AddGift_Click(object sender, RoutedEventArgs e)
        {
            var gift = new Gift
            {
                GiftName = "Новый подарок",
                GiftPrice = 500
            };

            DbMethods.AddGift(gift);
            LoadGifts_Click(null, null);
        }

        private void DeleteGift_Click(object sender, RoutedEventArgs e)
        {
            if (dgMain.SelectedItem is not Gift gift)
                return;

            DbMethods.DeleteGift(gift.GiftId);
            LoadGifts_Click(null, null);
        }

        /// <summary>
        /// ПРОДАЖИ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void LoadSales_Click(object sender, RoutedEventArgs e)
        {
            dgMain.ItemsSource = DbMethods.GetSales();
        }

        private void AddSale_Click(object sender, RoutedEventArgs e)
        {
            var sale = new Sale
            {
                CarId = 1,
                ClientId = 1,
                SaleDate = DateTime.Now,
                GiftId = null,
                GiftCount = 1
            };

            DbMethods.AddSale(sale);
            LoadSales_Click(null, null);
        }

        private void DeleteSale_Click(object sender, RoutedEventArgs e)
        {
            if (dgMain.SelectedItem is not Sale sale)
                return;

            DbMethods.DeleteSale(sale.SaleId);
            LoadSales_Click(null, null);
        }

        /// <summary>
        /// ЕСЛИ РЕДАКТИРУЕМЫЙ ЭЛЕМЕНТ ТЕКСТБОКС ,И ОГРАНИЧЕНИЯ ВВОДА,СТОЛБЫ С ЧИСЛАМИ БЕЗ БУКВ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void dgMain_PreparingCellForEdit(object sender, DataGridPreparingCellForEditEventArgs e)
        {
            if (e.EditingElement is TextBox tb)
            {
                var column = e.Column.Header.ToString();

                if (column == "YearMade" ||
                    column == "Price" ||
                    column == "GiftPrice" ||
                    column == "GiftCount" ||
                    column == "CarId" ||
                    column == "ClientId" ||
                    column == "SaleId" ||
                    column == "GiftId")
                {
                    tb.PreviewTextInput += OnlyNumbers;
                }

                tb.LostFocus += (s, ev) =>
                {
                    var binding = tb.GetBindingExpression(TextBox.TextProperty);
                    binding?.UpdateSource();
                };
            }
        }


        /// <summary>
        /// МЕТОД СОХРАНЯЕТ ИЗМЕНЕНИЯ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgMain_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {
            if (e.EditAction != DataGridEditAction.Commit)
                return;

            Dispatcher.InvokeAsync(() =>
            {
                try
                {
                    switch (e.Row.Item)
                    {
                        case Car car:
                            DbMethods.UpdateCar(car);
                            break;

                        case Client client:
                            DbMethods.UpdateClient(client);
                            break;

                        case Gift gift:
                            DbMethods.UpdateGift(gift);
                            break;

                        case Sale sale:
                            DbMethods.UpdateSale(sale);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("НЕ УДАЛОСЬ СОХРАНИТЬ: " + ex.Message);
                }
            });
        }

        
        /// <summary>
        /// ЕСЛИ ЦИФРА ВВОД,ИНАЧЕ ЗАПРЕТ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnlyNumbers(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }
    }
}
