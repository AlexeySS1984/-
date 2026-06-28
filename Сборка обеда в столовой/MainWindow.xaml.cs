using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Сборка_обеда_в_столовой.Data;

namespace Сборка_обеда_в_столовой
{
    public partial class MainWindow : Window
    {
        private readonly CanteenEntities _db = new CanteenEntities();
        private readonly List<Dish> _trayDishes = new List<Dish>();
        private readonly Dish _emptyDish = new Dish { Id = 0, Name = "— не выбрано —" };

        public MainWindow()
        {
            InitializeComponent();
            LoadMenu();
            LoadTrayComboBoxes();
            LoadFreeSeats();
            cbPayment.SelectedIndex = 0;
            RefreshTrayDisplay();
        }

        private void LoadMenu()
        {
            dgDishes.ItemsSource = _db.Dishes
                .Include("DishType")
                .OrderBy(d => d.TypeId)
                .ThenBy(d => d.Name)
                .ToList()
                .Select(d => new DishMenuItem
                {
                    TypeName = d.DishType?.Name ?? "",
                    Name = d.Name,
                    Price = d.Price,
                    Description = d.Description
                })
                .ToList();

            dgCombos.ItemsSource = _db.Combos
                .Include("Dishes")
                .OrderBy(c => c.Name)
                .ToList()
                .Select(c => new ComboMenuItem
                {
                    Name = c.Name,
                    Price = c.Price,
                    Description = c.Description,
                    DishesText = string.Join(", ", c.Dishes.Select(d => d.Name))
                })
                .ToList();
        }

        private void LoadTrayComboBoxes()
        {
            var types = _db.DishTypes.OrderBy(t => t.Id).ToList();
            var dishes = _db.Dishes.Include("DishType").ToList();

            foreach (var type in types)
            {
                var combo = GetComboBoxForType(type.Name);
                if (combo == null)
                    continue;

                var items = new List<Dish> { _emptyDish };
                items.AddRange(dishes.Where(d => d.TypeId == type.Id).OrderBy(d => d.Name));
                combo.ItemsSource = items;
                combo.SelectedIndex = 0;
            }
        }

        private ComboBox GetComboBoxForType(string typeName)
        {
            switch (typeName)
            {
                case "Суп": return cbSoup;
                case "Второе": return cbMain;
                case "Салат": return cbSalad;
                case "Напиток": return cbDrink;
                default: return null;
            }
        }

        private void LoadFreeSeats()
        {
            cbSeat.ItemsSource = _db.Seats
                .Where(s => !s.IsOccupied)
                .OrderBy(s => s.SeatNumber)
                .ToList();
        }

        private void TraySelection_Changed(object sender, SelectionChangedEventArgs e)
        {
            _trayDishes.Clear();

            AddIfSelected(cbSoup);
            AddIfSelected(cbMain);
            AddIfSelected(cbSalad);
            AddIfSelected(cbDrink);

            RefreshTrayDisplay();
        }

        private void AddIfSelected(ComboBox combo)
        {
            if (combo?.SelectedItem is Dish dish && dish.Id != 0)
                _trayDishes.Add(dish);
        }

        private void RefreshTrayDisplay()
        {
            var total = _trayDishes.Sum(d => d.Price);

            lbTray.ItemsSource = null;
            lbTray.ItemsSource = _trayDishes
                .Select(d => $"{d.DishType?.Name ?? ""}: {d.Name} — {d.Price:C0}")
                .ToList();

            txtTrayTotal.Text = _trayDishes.Count > 0
                ? $"Итого: {total:C0}"
                : "Поднос пуст";

            lbOrderItems.ItemsSource = null;
            lbOrderItems.ItemsSource = _trayDishes
                .Select(d => $"{d.Name} — {d.Price:C0}")
                .ToList();

            txtOrderTotal.Text = $"К оплате: {total:C0}";
            UpdateChange();
        }

        private void BtnClearTray_Click(object sender, RoutedEventArgs e)
        {
            cbSoup.SelectedIndex = 0;
            cbMain.SelectedIndex = 0;
            cbSalad.SelectedIndex = 0;
            cbDrink.SelectedIndex = 0;
        }

        private void CbPayment_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var isCash = cbPayment.SelectedIndex == 0;
            pnlCash.Visibility = isCash ? Visibility.Visible : Visibility.Collapsed;
            UpdateChange();
        }

        private void TxtCashGiven_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateChange();
        }

        private void CbSeat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void UpdateChange()
        {
            if (cbPayment.SelectedIndex != 0)
            {
                txtChange.Text = "";
                return;
            }

            var total = _trayDishes.Sum(d => d.Price);
            if (!decimal.TryParse(txtCashGiven.Text.Replace(',', '.'),
                NumberStyles.Any, CultureInfo.InvariantCulture, out var given))
            {
                txtChange.Text = "Введите сумму";
                return;
            }

            if (given < total)
                txtChange.Text = $"Недостаточно: не хватает {total - given:C0}";
            else
                txtChange.Text = $"Сдача: {given - total:C0}";
        }

        private void BtnPlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_trayDishes.Count == 0)
            {
                MessageBox.Show("Сначала соберите поднос на вкладке «Собрать поднос».", "Заказ пуст",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbSeat.SelectedItem == null)
            {
                MessageBox.Show("Выберите свободное место.", "Место не выбрано",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var total = _trayDishes.Sum(d => d.Price);
            var paymentMethod = ((ComboBoxItem)cbPayment.SelectedItem).Content.ToString();
            decimal? cashGiven = null;

            if (paymentMethod == "Наличные")
            {
                if (!decimal.TryParse(txtCashGiven.Text.Replace(',', '.'),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out var given) || given < total)
                {
                    MessageBox.Show("Укажите сумму наличными не меньше суммы заказа.", "Оплата",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                cashGiven = given;
            }

            var seat = (Seat)cbSeat.SelectedItem;

            var order = new Order
            {
                SeatId = seat.Id,
                PaymentMethod = paymentMethod,
                CashGiven = cashGiven,
                TotalPrice = total,
                OrderDate = DateTime.Now,
                OrderItems = _trayDishes.Select(d => new OrderItem { DishId = d.Id }).ToList()
            };

            _db.Orders.Add(order);
            seat.IsOccupied = true;
            _db.SaveChanges();

            var changeText = cashGiven.HasValue ? $"\nСдача: {cashGiven.Value - total:C0}" : "";
            MessageBox.Show($"Заказ №{order.Id} оформлен!\nМесто: №{seat.SeatNumber}\nСумма: {total:C0}{changeText}",
                "Готово", MessageBoxButton.OK, MessageBoxImage.Information);

            txtCashGiven.Clear();
            LoadFreeSeats();
            cbSeat.SelectedItem = null;
            BtnClearTray_Click(sender, e);
        }

        protected override void OnClosed(EventArgs e)
        {
            _db.Dispose();
            base.OnClosed(e);
        }

        private class DishMenuItem
        {
            public string TypeName { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public string Description { get; set; }
        }

        private class ComboMenuItem
        {
            public string Name { get; set; }
            public decimal Price { get; set; }
            public string Description { get; set; }
            public string DishesText { get; set; }
        }
    }
}
