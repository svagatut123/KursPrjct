using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace StreamingPlatformApp.pages
{
    public partial class LoginPage : Page
    {
        private readonly MainWindow _mainWindow;

        public LoginPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Text = string.Empty;
            string login = TxtLogin.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrWhiteSpace(login))
            {
                TxtError.Text = "Введите логин.";
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                TxtError.Text = "Пароль обязателен для входа.";
                return;
            }

            try
            {
                var user = Core.Context.Users
                    .Include(u => u.Roles)
                    .FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user == null)
                {
                    TxtError.Text = "Неверный логин или пароль.";
                    return;
                }

                if (!user.IsActive)
                {
                    TxtError.Text = "Учётная запись деактивирована.";
                    return;
                }

                Core.CurrentUser = user;
                _mainWindow.RefreshHeader();
                _mainWindow.SetStatus($"Выполнен вход: {user.FullName} ({user.Roles.RoleName}).");
                _mainWindow.MainFrame.Navigate(new ContentPage(_mainWindow));
            }
            catch (Exception ex)
            {
                TxtError.Text = "Ошибка подключения к базе данных: " + ex.Message;
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            _mainWindow.RefreshHeader();
            _mainWindow.SetStatus("Выполнен вход в гостевом режиме.");
            _mainWindow.MainFrame.Navigate(new ContentPage(_mainWindow));
        }
    }
}