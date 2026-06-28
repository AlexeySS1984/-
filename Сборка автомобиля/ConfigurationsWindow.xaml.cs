using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Сборка_автомобиля.Data;

namespace Сборка_автомобиля
{
    public partial class ConfigurationsWindow : Window
    {
        private readonly CarAssemblyEntities _db = new CarAssemblyEntities();

        public ConfigurationsWindow()
        {
            InitializeComponent();
            LoadPublicConfigurations();
        }

        private void LoadPublicConfigurations()
        {
            var currentUserId = App.CurrentUser.Id;

            var items = _db.CarConfigurations
                .Include("User")
                .Include("CarBody")
                .Where(c => c.IsPublic && c.UserId != currentUserId)
                .OrderByDescending(c => c.CreatedDate)
                .Select(c => new ConfigurationListItem
                {
                    Id = c.Id,
                    Name = c.Name,
                    AuthorName = c.User.FullName,
                    BodyName = c.CarBody.Name,
                    CreatedDate = c.CreatedDate
                })
                .ToList();

            dgConfigs.ItemsSource = items;

            if (items.Count == 0)
                txtDetails.Text = "Публичных конфигураций других пользователей пока нет.";
        }

        private void DgConfigs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(dgConfigs.SelectedItem is ConfigurationListItem selected))
            {
                txtDetails.Text = "Выберите конфигурацию из списка.";
                return;
            }

            var config = _db.CarConfigurations
                .Include("User")
                .Include("CarBody")
                .Include("Engine")
                .Include("Transmission")
                .Include("Wheel")
                .Include("Interior")
                .FirstOrDefault(c => c.Id == selected.Id);

            if (config == null)
            {
                txtDetails.Text = "Конфигурация не найдена.";
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine($"Название: {config.Name}");
            sb.AppendLine($"Автор: {config.User.FullName}");
            sb.AppendLine($"Дата: {config.CreatedDate:dd.MM.yyyy HH:mm}");
            sb.AppendLine();
            sb.AppendLine($"Кузов: {config.CarBody.Name} ({config.CarBody.BodyType})");
            sb.AppendLine($"Двигатель: {config.Engine.Name}, {config.Engine.Power} л.с.");
            sb.AppendLine($"Трансмиссия: {config.Transmission.Name} ({config.Transmission.Type})");
            sb.AppendLine($"Колёса: {config.Wheel.Name}, R{config.Wheel.Size}");
            sb.AppendLine($"Салон: {config.Interior.Name} ({config.Interior.Material})");

            txtDetails.Text = sb.ToString().TrimEnd();
        }

        protected override void OnClosed(System.EventArgs e)
        {
            _db.Dispose();
            base.OnClosed(e);
        }

        private class ConfigurationListItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string AuthorName { get; set; }
            public string BodyName { get; set; }
            public System.DateTime CreatedDate { get; set; }
        }
    }
}
