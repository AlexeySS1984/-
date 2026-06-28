using System;
using System.Windows;
using Сборка_автомобиля.Data;

namespace Сборка_автомобиля
{
    public partial class App : Application
    {
        public static User CurrentUser { get; set; }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                using (var db = new CarAssemblyEntities())
                {
                    db.Database.Connection.Open();
                    db.Database.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных CarAssemblyDB.\r\n" +
                    "Убедитесь, что выполнен скрипт Database\\04_CarAssemblyDB.sql " +
                    "и строка подключения CarAssemblyEntities в App.config верна.\r\n\r\n" +
                    ex.Message,
                    "Сборка автомобиля",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown();
                return;
            }

            new LoginWindow().Show();
        }
    }
}
