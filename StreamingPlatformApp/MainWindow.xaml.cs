using System.Windows;
using StreamingPlatformApp.pages;

namespace StreamingPlatformApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            App.ApplyTheme(Core.IsDarkTheme);
            RefreshHeader();
            MainFrame.Navigate(new LoginPage(this));
        }

        public void RefreshHeader()
        {
            if (Core.CurrentUser != null)
            {
                TxtUserFullName.Text = Core.CurrentUser.FullName;
                string roleName = Core.CurrentUser.Roles != null ? Core.CurrentUser.Roles.RoleName : "Пользователь";
                TxtUserRole.Text = "Роль: " + roleName;
            }
            else
            {
                TxtUserFullName.Text = "Гостевой режим";
                TxtUserRole.Text = "Роль: Гость";
            }

            string role = Core.CurrentUser?.Roles?.RoleName ?? "Гость";
            bool isAuthorized = Core.CurrentUser != null;
            bool isAdminOrModerator = role == "Администратор" || role == "Модератор";

            BtnNavPlaylists.IsEnabled = isAuthorized;
            BtnNavSubscriptions.IsEnabled = isAdminOrModerator;
            BtnNavReports.IsEnabled = isAdminOrModerator;
        }

        public void SetStatus(string message)
        {
            TxtStatusInfo.Text = message;
        }

        private void BtnToggleTheme_Click(object sender, RoutedEventArgs e)
        {
            App.ApplyTheme(!Core.IsDarkTheme);
            SetStatus(Core.IsDarkTheme ? "Включена тёмная тема." : "Включена светлая тема.");
        }

        private void BtnNavLogin_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LoginPage(this));
        }

        private void BtnNavContent_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ContentPage(this));
        }

        private void BtnNavPlaylists_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null)
            {
                MessageBox.Show("Для работы с плейлистами и историей выполните вход.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            MainFrame.Navigate(new PlaylistsHistoryPage(this));
        }

        private void BtnNavSubscriptions_Click(object sender, RoutedEventArgs e)
        {
            string role = Core.CurrentUser?.Roles?.RoleName ?? "";
            if (role != "Администратор" && role != "Модератор")
            {
                MessageBox.Show("Раздел подписок доступен только Администратору и Модератору.", "Доступ ограничен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            MainFrame.Navigate(new SubscriptionsPage(this));
        }

        private void BtnNavReports_Click(object sender, RoutedEventArgs e)
        {
            string role = Core.CurrentUser?.Roles?.RoleName ?? "";
            if (role != "Администратор" && role != "Модератор")
            {
                MessageBox.Show("Раздел отчётов доступен только Администратору и Модератору.", "Доступ ограничен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            MainFrame.Navigate(new ReportsPage(this));
        }
    }
}