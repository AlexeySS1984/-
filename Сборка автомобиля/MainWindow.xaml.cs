using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Сборка_автомобиля.Data;

namespace Сборка_автомобиля
{
    public partial class MainWindow : Window
    {
        private readonly CarAssemblyEntities _db = new CarAssemblyEntities();

        public MainWindow()
        {
            InitializeComponent();
            txtWelcome.Text = $"Добро пожаловать, {App.CurrentUser.FullName}!";
            LoadBodies();
        }

        private void LoadBodies()
        {
            cbBody.ItemsSource = _db.CarBodies.OrderBy(b => b.Name).ToList();
        }

        private void CbBody_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbBody.SelectedItem is CarBody body)
            {
                cbEngine.ItemsSource = _db.Engines.Where(x => x.CarBodyId == body.Id).OrderBy(x => x.Name).ToList();
                cbTransmission.ItemsSource = _db.Transmissions.Where(x => x.CarBodyId == body.Id).OrderBy(x => x.Name).ToList();
                cbWheels.ItemsSource = _db.Wheels.Where(x => x.CarBodyId == body.Id).OrderBy(x => x.Name).ToList();
                cbInterior.ItemsSource = _db.Interiors.Where(x => x.CarBodyId == body.Id).OrderBy(x => x.Name).ToList();

                cbEngine.IsEnabled = true;
                cbTransmission.IsEnabled = true;
                cbWheels.IsEnabled = true;
                cbInterior.IsEnabled = true;

                cbEngine.SelectedIndex = cbTransmission.SelectedIndex = cbWheels.SelectedIndex = cbInterior.SelectedIndex = -1;
            }
            else
            {
                cbEngine.ItemsSource = cbTransmission.ItemsSource = cbWheels.ItemsSource = cbInterior.ItemsSource = null;
                cbEngine.IsEnabled = cbTransmission.IsEnabled = cbWheels.IsEnabled = cbInterior.IsEnabled = false;
            }

            UpdateSpecs(sender, e);
        }

        private void UpdateSpecs(object sender, SelectionChangedEventArgs e)
        {
            var body = cbBody.SelectedItem as CarBody;
            var engine = cbEngine.SelectedItem as Engine;
            var transmission = cbTransmission.SelectedItem as Transmission;
            var wheels = cbWheels.SelectedItem as Wheel;
            var interior = cbInterior.SelectedItem as Interior;

            if (body == null)
            {
                txtSpecs.Text = "Выберите кузов, чтобы начать сборку.";
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine($"Кузов: {body.Name} ({body.BodyType})");
            sb.AppendLine();

            if (engine != null)
                sb.AppendLine($"Двигатель: {engine.Name}, мощность {engine.Power} л.с.");
            else
                sb.AppendLine("Двигатель: не выбран");

            if (transmission != null)
                sb.AppendLine($"Трансмиссия: {transmission.Name} ({transmission.Type})");
            else
                sb.AppendLine("Трансмиссия: не выбрана");

            if (wheels != null)
                sb.AppendLine($"Колёса: {wheels.Name}, размер R{wheels.Size}");
            else
                sb.AppendLine("Колёса: не выбраны");

            if (interior != null)
                sb.AppendLine($"Салон: {interior.Name} ({interior.Material})");
            else
                sb.AppendLine("Салон: не выбран");

            if (engine != null && transmission != null && wheels != null && interior != null)
            {
                sb.AppendLine();
                sb.AppendLine("✓ Конфигурация полная — можно сохранить.");
            }

            txtSpecs.Text = sb.ToString().TrimEnd();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var body = cbBody.SelectedItem as CarBody;
            var engine = cbEngine.SelectedItem as Engine;
            var transmission = cbTransmission.SelectedItem as Transmission;
            var wheels = cbWheels.SelectedItem as Wheel;
            var interior = cbInterior.SelectedItem as Interior;
            var name = txtConfigName.Text.Trim();

            if (body == null || engine == null || transmission == null || wheels == null || interior == null)
            {
                MessageBox.Show("Выберите все комплектующие перед сохранением.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название конфигурации.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _db.CarConfigurations.Add(new CarConfiguration
            {
                UserId = App.CurrentUser.Id,
                BodyId = body.Id,
                EngineId = engine.Id,
                TransmissionId = transmission.Id,
                WheelId = wheels.Id,
                InteriorId = interior.Id,
                Name = name,
                CreatedDate = DateTime.Now,
                IsPublic = chkPublic.IsChecked == true
            });
            _db.SaveChanges();

            MessageBox.Show("Конфигурация успешно сохранена!", "Готово",
                MessageBoxButton.OK, MessageBoxImage.Information);
            txtConfigName.Clear();
        }

        private void BtnPublicConfigs_Click(object sender, RoutedEventArgs e)
        {
            var window = new ConfigurationsWindow();
            window.Owner = this;
            window.ShowDialog();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            new LoginWindow().Show();
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _db.Dispose();
            base.OnClosed(e);
        }
    }
}
