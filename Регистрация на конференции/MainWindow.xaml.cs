using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Регистрация_на_конференции.Data;

namespace Регистрация_на_конференции
{
    public partial class MainWindow : Window
    {
        private readonly ConferenceEntities _db = new ConferenceEntities();
        private User _currentUser;

        public MainWindow()
        {
            InitializeComponent();
            dpCalendarDate.SelectedDate = DateTime.Today;
            LoadCalendarConferences();
            LoadRegistrationConferences();
            LoadViewData();
        }

        private void LoadCalendarConferences()
        {
            if (dpCalendarDate.SelectedDate == null)
                return;

            var date = dpCalendarDate.SelectedDate.Value.Date;
            dgCalendarConferences.ItemsSource = _db.Conferences
                .Where(c => c.StartDate <= date && c.EndDate >= date)
                .OrderBy(c => c.StartDate)
                .ToList();
            txtCalendarDescription.Text = string.Empty;
        }

        private void LoadRegistrationConferences()
        {
            cbRegistrationConference.ItemsSource = _db.Conferences
                .OrderBy(c => c.StartDate)
                .ToList();
        }

        private void LoadViewData()
        {
            lbUsers.ItemsSource = _db.Users.OrderBy(u => u.FullName).ToList();
            lbConferences.ItemsSource = _db.Conferences.OrderBy(c => c.StartDate).ToList();
        }

        private void DpCalendarDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadCalendarConferences();
        }

        private void BtnRefreshCalendar_Click(object sender, RoutedEventArgs e)
        {
            LoadCalendarConferences();
        }

        private void DgCalendarConferences_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgCalendarConferences.SelectedItem is Conference conference)
                txtCalendarDescription.Text = conference.Description;
            else
                txtCalendarDescription.Text = string.Empty;
        }

        private void CbRegistrationConference_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbRegistrationConference.SelectedItem is Conference conference)
            {
                txtRegConferenceTitle.Text = conference.Title;
                txtRegConferenceDates.Text = $"{conference.StartDate:dd.MM.yyyy} — {conference.EndDate:dd.MM.yyyy}";
                txtRegConferenceLocation.Text = conference.Location;
                txtRegConferenceSpeaker.Text = conference.Speaker;
            }
            else
            {
                txtRegConferenceTitle.Text = string.Empty;
                txtRegConferenceDates.Text = string.Empty;
                txtRegConferenceLocation.Text = string.Empty;
                txtRegConferenceSpeaker.Text = string.Empty;
            }
        }

        private void BtnFindUser_Click(object sender, RoutedEventArgs e)
        {
            FindUserByLogin();
        }

        private void FindUserByLogin()
        {
            var login = txtLogin.Text?.Trim();
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин.", "Поиск", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _currentUser = _db.Users.FirstOrDefault(u => u.Login == login);
            if (_currentUser == null)
            {
                ClearUserFields();
                MessageBox.Show("Пользователь с таким логином не найден.", "Поиск",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            txtFullName.Text = _currentUser.FullName;
            txtEmail.Text = _currentUser.Email;
            txtPhone.Text = _currentUser.Phone ?? string.Empty;
            txtOrganization.Text = _currentUser.Organization ?? string.Empty;
        }

        private void ClearUserFields()
        {
            _currentUser = null;
            txtFullName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtOrganization.Text = string.Empty;
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null)
            {
                FindUserByLogin();
                if (_currentUser == null)
                    return;
            }

            if (cbRegistrationConference.SelectedItem is Conference conference == false)
            {
                MessageBox.Show("Выберите конференцию.", "Регистрация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var exists = _db.Registrations.Any(r =>
                r.ConferenceId == conference.Id && r.UserId == _currentUser.Id);
            if (exists)
            {
                MessageBox.Show("Вы уже зарегистрированы на эту конференцию.", "Регистрация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _db.Registrations.Add(new Registration
            {
                ConferenceId = conference.Id,
                UserId = _currentUser.Id,
                RegistrationDate = DateTime.Now
            });
            _db.SaveChanges();

            MessageBox.Show($"Регистрация на «{conference.Title}» успешно выполнена!", "Регистрация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            LoadViewData();
        }

        private void LbUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbUsers.SelectedItem is User user)
            {
                txtUserLogin.Text = $"Логин: {user.Login}";
                txtUserEmail.Text = $"E-mail: {user.Email}";
                txtUserPhone.Text = $"Телефон: {user.Phone ?? "—"}";
                txtUserOrganization.Text = $"Организация: {user.Organization ?? "—"}";

                var conferences = _db.Registrations
                    .Where(r => r.UserId == user.Id)
                    .Select(r => r.Conference.Title)
                    .ToList();

                txtUserRegistrations.Text = conferences.Count > 0
                    ? "Зарегистрирован на: " + string.Join(", ", conferences)
                    : "Нет регистраций на конференции.";
            }
            else
            {
                txtUserLogin.Text = string.Empty;
                txtUserEmail.Text = string.Empty;
                txtUserPhone.Text = string.Empty;
                txtUserOrganization.Text = string.Empty;
                txtUserRegistrations.Text = string.Empty;
            }
        }

        private void LbConferences_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbConferences.SelectedItem is Conference conference)
            {
                txtConfDates.Text = $"Даты: {conference.StartDate:dd.MM.yyyy} — {conference.EndDate:dd.MM.yyyy}";
                txtConfLocation.Text = $"Место: {conference.Location}";
                txtConfSpeaker.Text = $"Докладчик: {conference.Speaker}";
                txtConfDescription.Text = conference.Description;

                var participants = _db.Registrations
                    .Where(r => r.ConferenceId == conference.Id)
                    .Select(r => r.User.FullName)
                    .ToList();

                txtConfParticipants.Text = participants.Count > 0
                    ? "Участники: " + string.Join(", ", participants)
                    : "Пока нет зарегистрированных участников.";
            }
            else
            {
                txtConfDates.Text = string.Empty;
                txtConfLocation.Text = string.Empty;
                txtConfSpeaker.Text = string.Empty;
                txtConfDescription.Text = string.Empty;
                txtConfParticipants.Text = string.Empty;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _db.Dispose();
            base.OnClosed(e);
        }
    }
}
