using System;
using System.Linq;
using System.Windows;
using Оценка_отелей.Data;

namespace Оценка_отелей
{
    public partial class HotelDetailWindow : Window
    {
        private readonly HotelsEntities _db = new HotelsEntities();
        private readonly int _hotelId;

        public HotelDetailWindow(int hotelId)
        {
            _hotelId = hotelId;
            InitializeComponent();
            LoadHotel();
            LoadReviews();
        }

        private void LoadHotel()
        {
            var hotel = _db.Hotels.Find(_hotelId);
            if (hotel == null)
            {
                MessageBox.Show("Отель не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            txtHotelName.Text = hotel.Name;
            txtHotelCity.Text = $"Город: {hotel.City}";
            txtHotelAddress.Text = $"Адрес: {hotel.Address}";
            txtHotelDescription.Text = hotel.Description;
            Title = hotel.Name;
        }

        private void LoadReviews()
        {
            dgReviews.ItemsSource = _db.Reviews
                .Where(r => r.HotelId == _hotelId)
                .OrderByDescending(r => r.ReviewDate)
                .ToList();
        }

        private int GetRating(System.Windows.Controls.ComboBox combo)
        {
            return combo.SelectedIndex + 1;
        }

        private void BtnSubmitReview_Click(object sender, RoutedEventArgs e)
        {
            var review = new Review
            {
                HotelId = _hotelId,
                UserId = App.CurrentUser.Id,
                CleanlinessRating = GetRating(cbCleanliness),
                ServiceRating = GetRating(cbService),
                ComfortRating = GetRating(cbComfort),
                LocationRating = GetRating(cbLocation),
                Comment = txtComment.Text.Trim(),
                ReviewDate = DateTime.Now
            };

            _db.Reviews.Add(review);
            _db.SaveChanges();

            MessageBox.Show("Отзыв успешно добавлен!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            txtComment.Clear();
            LoadReviews();
        }

        protected override void OnClosed(EventArgs e)
        {
            _db.Dispose();
            base.OnClosed(e);
        }
    }
}
