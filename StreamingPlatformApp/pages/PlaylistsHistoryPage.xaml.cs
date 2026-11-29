using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace StreamingPlatformApp.pages
{
    public partial class PlaylistsHistoryPage : Page
    {
        private readonly MainWindow _mainWindow;

        public PlaylistsHistoryPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            LoadData();
        }

        private void LoadData()
        {
            GridPlaylists.ItemsSource = Core.Context.Playlists
                .Include(p => p.Users)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            GridHistory.ItemsSource = Core.Context.PlaybackHistory
                .Include(h => h.MediaContent)
                .Include(h => h.Users)
                .OrderByDescending(h => h.ViewedAt)
                .ToList();
        }

        private void BtnAddPlaylist_Click(object sender, RoutedEventArgs e)
        {
            string name = TxtNewPlaylist.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название нового плейлиста.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Core.CurrentUser == null)
            {
                return;
            }

            var playlist = new Playlists
            {
                UserId = Core.CurrentUser.UserId,
                PlaylistName = name,
                IsPublic = false,
                CreatedAt = DateTime.Now
            };

            Core.Context.Playlists.Add(playlist);
            Core.Context.SaveChanges();
            TxtNewPlaylist.Text = string.Empty;
            LoadData();
            _mainWindow.SetStatus("Плейлист создан.");
        }
    }
}