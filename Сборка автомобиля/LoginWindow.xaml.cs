using System.Linq;
using System.Windows;
using Сборка_автомобиля.Data;

namespace Сборка_автомобиля
{
    public partial class LoginWindow : Window
    {
        private readonly CarAssemblyEntities _db = new CarAssemblyEntities();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var login = txtLogin.Text.Trim();
            var password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = _db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OpenMainWindow(user);
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            var login = txtRegLogin.Text.Trim();
            var password = txtRegPassword.Password;
            var fullName = txtRegFullName.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_db.Users.Any(u => u.Login == login))
            {
                MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = new User
            {
                Login = login,
                Password = password,
                FullName = fullName
            };
            _db.Users.Add(user);
            _db.SaveChanges();

            MessageBox.Show("Регистрация успешна!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            OpenMainWindow(user);
        }

        private void OpenMainWindow(User user)
        {
            App.CurrentUser = user;
            var main = new MainWindow();
            main.Show();
            Close();
        }

        protected override void OnClosed(System.EventArgs e)
        {
            _db.Dispose();
            base.OnClosed(e);
        }
    }
}
