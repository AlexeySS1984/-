using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Оценка_отелей.Data;

namespace Оценка_отелей
{
    public partial class MainWindow : Window
    {
        private readonly HotelsEntities _db = new HotelsEntities();

        public MainWindow()
        {
            InitializeComponent();
            txtWelcome.Text = $"Добро пожаловать, {App.CurrentUser.FullName}!";
            LoadHotels();
        }

        private void LoadHotels(string search = "")
        {
            var query = _db.Hotels.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(h =>
                    h.Name.ToLower().Contains(term) ||
                    h.City.ToLower().Contains(term) ||
                    h.Address.ToLower().Contains(term) ||
                    h.Description.ToLower().Contains(term));
            }
            dgHotels.ItemsSource = query.OrderBy(h => h.Name).ToList();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadHotels(txtSearch.Text);
        }

        private void DgHotels_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnOpenHotel.IsEnabled = dgHotels.SelectedItem != null;
        }

        private void BtnOpenHotel_Click(object sender, RoutedEventArgs e)
        {
            if (dgHotels.SelectedItem is Hotel hotel)
            {
                var detail = new HotelDetailWindow(hotel.Id);
                detail.ShowDialog();
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var login = new LoginWindow();
            login.Show();
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _db.Dispose();
            base.OnClosed(e);
        }
    }
}
