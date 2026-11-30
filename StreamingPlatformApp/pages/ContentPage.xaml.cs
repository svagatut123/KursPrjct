using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace StreamingPlatformApp.pages
{
    public partial class ContentPage : Page
    {
        private readonly MainWindow _mainWindow;
        private List<MediaContent> _allItems = new List<MediaContent>();
        private MediaContent _selectedItem;
        private Border _selectedBorder;
        private bool _isFiltersReady;

        public ContentPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            ConfigurePermissions();
            LoadFilters();
            LoadContent();
        }

        private void ConfigurePermissions()
        {
            string role = Core.CurrentUser?.Roles?.RoleName ?? "Гость";
            bool canManage = role == "Администратор" || role == "Модератор";

            BtnAddContent.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            BtnEditContent.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            BtnDeleteContent.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadFilters()
        {
            _isFiltersReady = false;

            var genres = Core.Context.Genres.OrderBy(g => g.GenreName).ToList();
            genres.Insert(0, new Genres { GenreId = 0, GenreName = "Все жанры" });
            CmbGenre.ItemsSource = genres;
            CmbGenre.SelectedIndex = 0;

            var types = Core.Context.ContentTypes.OrderBy(t => t.TypeName).ToList();
            types.Insert(0, new ContentTypes { ContentTypeId = 0, TypeName = "Все типы" });
            CmbContentType.ItemsSource = types;
            CmbContentType.SelectedIndex = 0;

            _isFiltersReady = true;
        }

        public void LoadContent()
        {
            try
            {
                string role = Core.CurrentUser?.Roles?.RoleName ?? "Гость";
                var query = Core.Context.MediaContent
                    .Include(m => m.Genres)
                    .Include(m => m.ContentTypes)
                    .AsQueryable();

                if (role != "Администратор" && role != "Модератор")
                {
                    query = query.Where(m => m.ModerationStatus == "Одобрено");
                }

                _allItems = query.ToList();
                _selectedItem = null;
                _selectedBorder = null;
                TxtSelectedInfo.Text = string.Empty;

                ApplyFilterAndSort();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки каталога: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilterAndSort()
        {
            if (!_isFiltersReady || _allItems == null)
            {
                return;
            }

            string search = (TxtSearch?.Text ?? string.Empty).Trim().ToLower();
            int selectedGenreId = CmbGenre?.SelectedValue is int gId ? gId : 0;
            int selectedTypeId = CmbContentType?.SelectedValue is int tId ? tId : 0;

            var filtered = _allItems.Where(item =>
            {
                bool matchesSearch = string.IsNullOrEmpty(search)
                    || (item.Title != null && item.Title.ToLower().Contains(search))
                    || (item.AuthorName != null && item.AuthorName.ToLower().Contains(search));

                bool matchesGenre = selectedGenreId == 0 || item.GenreId == selectedGenreId;
                bool matchesType = selectedTypeId == 0 || item.ContentTypeId == selectedTypeId;

                return matchesSearch && matchesGenre && matchesType;
            });

            string sortTag = (CmbSort?.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "TitleAsc";
            switch (sortTag)
            {
                case "TitleDesc":
                    filtered = filtered.OrderByDescending(x => x.Title);
                    break;
                case "DurationAsc":
                    filtered = filtered.OrderBy(x => x.DurationSeconds);
                    break;
                case "DurationDesc":
                    filtered = filtered.OrderByDescending(x => x.DurationSeconds);
                    break;
                case "PlaysDesc":
                    filtered = filtered.OrderByDescending(x => x.PlaysCount);
                    break;
                default:
                    filtered = filtered.OrderBy(x => x.Title);
                    break;
            }

            var result = filtered.ToList();
            GridContentCards.ItemsSource = result;
            _mainWindow.SetStatus($"Отображено позиций: {result.Count} из {_allItems.Count}.");
        }

        private void Card_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!(sender is Border border) || !(border.DataContext is MediaContent item))
            {
                return;
            }

            if (_selectedBorder != null)
            {
                _selectedBorder.BorderBrush = (Brush)Application.Current.FindResource("BorderBrushCustom");
                _selectedBorder.BorderThickness = new Thickness(1.5);
            }

            _selectedBorder = border;
            _selectedItem = item;
            _selectedBorder.BorderBrush = (Brush)Application.Current.FindResource("AccentBrush");
            _selectedBorder.BorderThickness = new Thickness(3);
            TxtSelectedInfo.Text = $"Выбрано: {item.Title} — {item.AuthorName}";
        }

        private void FilterOrSortChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilterAndSort();
        }

        private void FilterOrSortChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilterAndSort();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = string.Empty;
            CmbGenre.SelectedIndex = 0;
            CmbContentType.SelectedIndex = 0;
            CmbSort.SelectedIndex = 0;
            ApplyFilterAndSort();
        }

        private void BtnAddContent_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.MainFrame.Navigate(new AddEditContentPage(_mainWindow, null));
        }

        private void BtnEditContent_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null)
            {
                MessageBox.Show("Нажмите на карточку контента для выбора перед редактированием.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _mainWindow.MainFrame.Navigate(new AddEditContentPage(_mainWindow, _selectedItem));
        }

        private void BtnDeleteContent_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null)
            {
                MessageBox.Show("Нажмите на карточку контента для выбора перед удалением.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirm = MessageBox.Show($"Удалить «{_selectedItem.Title}» ({_selectedItem.AuthorName})?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                Core.Context.MediaContent.Remove(_selectedItem);
                Core.Context.SaveChanges();
                LoadContent();
                _mainWindow.SetStatus("Запись контента удалена из базы данных.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить запись: " + ex.Message,
                    "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}

namespace StreamingPlatformApp
{
    public partial class MediaContent
    {
        public string FormattedDuration
        {
            get
            {
                TimeSpan ts = TimeSpan.FromSeconds(DurationSeconds);
                return ts.Hours > 0
                    ? ts.ToString(@"hh\:mm\:ss")
                    : ts.ToString(@"mm\:ss");
            }
        }

        /// <summary>
        /// Загружает фото контента по ссылке CoverUrl (при наличии интернета),
        /// при её отсутствии — из CoverData в БД, а иначе — логотип /images/logo.png.
        /// </summary>
        public ImageSource CoverPreview
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(CoverUrl))
                {
                    try
                    {
                        if (Uri.TryCreate(CoverUrl.Trim(), UriKind.Absolute, out Uri uri) &&
                            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                        {
                            var bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.UriSource = uri;
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.EndInit();
                            if (bitmap.CanFreeze)
                            {
                                bitmap.Freeze();
                            }
                            return bitmap;
                        }
                    }
                    catch
                    {
                        // Если ссылка не загрузилась — переходим к резервным вариантам
                    }
                }

                if (CoverData != null && CoverData.Length > 0)
                {
                    try
                    {
                        using (var ms = new MemoryStream(CoverData))
                        {
                            var bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.StreamSource = ms;
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.EndInit();
                            bitmap.Freeze();
                            return bitmap;
                        }
                    }
                    catch
                    {
                        // Игнорируем ошибку декодирования байтов
                    }
                }

                var fallback = new BitmapImage(new Uri("pack://application:,,,/images/logo.png"));
                fallback.Freeze();
                return fallback;
            }
        }
    }
}