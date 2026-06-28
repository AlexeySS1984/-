using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Практические_задания.Data;

namespace Практические_задания
{
    public partial class MainWindow : Window
    {
        private readonly BarbershopEntities _db = new BarbershopEntities();
        private bool _priceAscending = true;
        private int? _selectedHairstyleId;

        public MainWindow()
        {
            InitializeComponent();
            LoadHairstyles();
            LoadMasters();
            dpAppointmentDate.SelectedDate = DateTime.Today;
            dpMasterDate.SelectedDate = DateTime.Today;
        }

        private void LoadHairstyles()
        {
            var query = _db.Hairstyles.AsQueryable();
            query = _priceAscending ? query.OrderBy(h => h.Price) : query.OrderByDescending(h => h.Price);
            dgHairstyles.ItemsSource = query.ToList();
        }

        private void LoadMasters()
        {
            lbMasters.ItemsSource = _db.Masters.ToList();
            cbAppointmentMaster.ItemsSource = _db.Masters.ToList();
            cbMasterOnly.ItemsSource = _db.Masters.ToList();
        }

        private void BtnSortPrice_Click(object sender, RoutedEventArgs e)
        {
            _priceAscending = !_priceAscending;
            btnSortPrice.Content = _priceAscending ? "Цена ↑" : "Цена ↓";
            LoadHairstyles();
        }

        private void DgHairstyles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedHairstyleId = (dgHairstyles.SelectedItem as Hairstyle)?.Id;
            if (dgHairstyles.SelectedItem is Hairstyle h)
                txtSelectedHairstyle.Text = $"Выбрано: {h.Name} ({h.Price:C0})";
            else
                txtSelectedHairstyle.Text = "Прическа не выбрана";
        }

        private void CbMasterOnly_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshMasterTimes();
        }

        private void DpMasterDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshMasterTimes();
        }

        private void LbMasters_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbMasters.SelectedItem is Master master)
                cbMasterOnly.SelectedItem = master;
            RefreshMasterTimes();
        }

        private void RefreshMasterTimes()
        {
            cbMasterTime.ItemsSource = GetFreeTimes(cbMasterOnly.SelectedItem as Master, dpMasterDate.SelectedDate);
        }

        private void DpAppointmentDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshAppointmentTimes();
        }

        private void CbAppointmentMaster_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshAppointmentTimes();
        }

        private void RefreshAppointmentTimes()
        {
            cbAppointmentTime.ItemsSource = GetFreeTimes(cbAppointmentMaster.SelectedItem as Master, dpAppointmentDate.SelectedDate);
        }

        private List<string> GetFreeTimes(Master master, DateTime? date)
        {
            if (master == null || date == null)
                return new List<string>();

            var selectedDate = date.Value.Date;

            var busy = _db.Appointments
                .Where(a => a.MasterId == master.Id && a.AppointmentDate == selectedDate)
                .Select(a => a.AppointmentTime)
                .ToList();

            var slots = new List<string>();
            for (var t = new TimeSpan(9, 0, 0); t <= new TimeSpan(18, 0, 0); t = t.Add(TimeSpan.FromMinutes(30)))
            {
                if (!busy.Any(b => b.Hours == t.Hours && b.Minutes == t.Minutes))
                    slots.Add(t.ToString(@"hh\:mm"));
            }
            return slots;
        }

        private void BtnBookWithHairstyle_Click(object sender, RoutedEventArgs e)
        {
            if (cbAppointmentMaster.SelectedItem == null)
            {
                MessageBox.Show("Выберите мастера.");
                return;
            }
            if (dpAppointmentDate.SelectedDate == null || cbAppointmentTime.SelectedItem == null)
            {
                MessageBox.Show("Выберите дату и свободное время.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtClientName.Text))
            {
                MessageBox.Show("Введите имя клиента.");
                return;
            }

            var master = (Master)cbAppointmentMaster.SelectedItem;
            var time = TimeSpan.Parse(cbAppointmentTime.SelectedItem.ToString());

            _db.Appointments.Add(new Appointment
            {
                MasterId = master.Id,
                HairstyleId = _selectedHairstyleId,
                ClientName = txtClientName.Text.Trim(),
                AppointmentDate = dpAppointmentDate.SelectedDate.Value.Date,
                AppointmentTime = time
            });
            _db.SaveChanges();
            MessageBox.Show("Запись успешно создана!");
            RefreshAppointmentTimes();
        }

        private void BtnBookMasterOnly_Click(object sender, RoutedEventArgs e)
        {
            if (cbMasterOnly.SelectedItem == null)
            {
                MessageBox.Show("Выберите мастера.");
                return;
            }
            if (dpMasterDate.SelectedDate == null || cbMasterTime.SelectedItem == null)
            {
                MessageBox.Show("Выберите дату и свободное время.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMasterClientName.Text))
            {
                MessageBox.Show("Введите имя клиента.");
                return;
            }

            var master = (Master)cbMasterOnly.SelectedItem;
            var time = TimeSpan.Parse(cbMasterTime.SelectedItem.ToString());

            _db.Appointments.Add(new Appointment
            {
                MasterId = master.Id,
                HairstyleId = null,
                ClientName = txtMasterClientName.Text.Trim(),
                AppointmentDate = dpMasterDate.SelectedDate.Value.Date,
                AppointmentTime = time
            });
            _db.SaveChanges();
            MessageBox.Show("Запись к мастеру создана!");
            RefreshMasterTimes();
        }

        protected override void OnClosed(EventArgs e)
        {
            _db.Dispose();
            base.OnClosed(e);
        }
    }
}
