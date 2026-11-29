using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace StreamingPlatformApp.pages
{
    public partial class SubscriptionsPage : Page
    {
        private readonly MainWindow _mainWindow;

        public SubscriptionsPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            LoadSubscriptions();
        }

        private void LoadSubscriptions()
        {
            GridSubscriptions.ItemsSource = Core.Context.UserSubscriptions
                .Include(s => s.Users)
                .Include(s => s.SubscriptionPlans)
                .OrderByDescending(s => s.StartDate)
                .ToList();
        }

        private void BtnUpdateStatus_Click(object sender, RoutedEventArgs e)
        {
            if (!(GridSubscriptions.SelectedItem is UserSubscriptions selected))
            {
                MessageBox.Show("Выберите подписку.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string newStatus = (CmbNewStatus.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (string.IsNullOrEmpty(newStatus))
            {
                return;
            }

            selected.Status = newStatus;
            Core.Context.SaveChanges();
            LoadSubscriptions();
            _mainWindow.SetStatus($"Статус подписки изменён на «{newStatus}».");
        }

        private void BtnDeleteSub_Click(object sender, RoutedEventArgs e)
        {
            if (!(GridSubscriptions.SelectedItem is UserSubscriptions selected))
            {
                MessageBox.Show("Выберите подписку для удаления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                Core.Context.UserSubscriptions.Remove(selected);
                Core.Context.SaveChanges();
                LoadSubscriptions();
                _mainWindow.SetStatus("Запись подписки удалена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении подписки: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}