using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace StreamingPlatformApp.pages
{
    public partial class AddEditContentPage : Page
    {
        private readonly MainWindow _mainWindow;
        private readonly MediaContent _currentItem;
        private readonly bool _isNew;

        public AddEditContentPage(MainWindow mainWindow, MediaContent item)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            _currentItem = item;
            _isNew = item == null;

            LoadCombos();

            if (_isNew)
            {
                TxtHeader.Text = "Добавление медиаконтента";
                CmbStatus.SelectedIndex = 0;
            }
            else
            {
                TxtHeader.Text = "Редактирование медиаконтента";
                TxtTitle.Text = _currentItem.Title;
                TxtAuthor.Text = _currentItem.AuthorName;
                TxtDuration.Text = _currentItem.DurationSeconds.ToString();
                CmbGenre.SelectedValue = _currentItem.GenreId;
                CmbType.SelectedValue = _currentItem.ContentTypeId;
                TxtCoverUrl.Text = _currentItem.CoverUrl ?? string.Empty;
                ImgPreview.Source = _currentItem.CoverPreview;

                foreach (ComboBoxItem cbItem in CmbStatus.Items)
                {
                    if (cbItem.Content?.ToString() == _currentItem.ModerationStatus)
                    {
                        CmbStatus.SelectedItem = cbItem;
                        break;
                    }
                }
            }
        }

        private void LoadCombos()
        {
            CmbGenre.ItemsSource = Core.Context.Genres.OrderBy(g => g.GenreName).ToList();
            CmbType.ItemsSource = Core.Context.ContentTypes.OrderBy(t => t.TypeName).ToList();

            if (CmbGenre.Items.Count > 0) CmbGenre.SelectedIndex = 0;
            if (CmbType.Items.Count > 0) CmbType.SelectedIndex = 0;
        }

        private void BtnPreviewUrl_Click(object sender, RoutedEventArgs e)
        {
            string url = TxtCoverUrl.Text.Trim();
            if (string.IsNullOrWhiteSpace(url))
            {
                ImgPreview.Source = new BitmapImage(new Uri("pack://application:,,,/images/logo.png"));
                return;
            }

            try
            {
                if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uri) ||
                    (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                {
                    MessageBox.Show("Введите корректную ссылку, начинающуюся с http:// или https://.",
                        "Проверка ссылки", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = uri;
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                ImgPreview.Source = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить фото по ссылке: " + ex.Message,
                    "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string title = TxtTitle.Text.Trim();
            string author = TxtAuthor.Text.Trim();
            string coverUrl = TxtCoverUrl.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введите название контента.", "Проверка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Введите имя автора или исполнителя.", "Проверка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtDuration.Text.Trim(), out int duration) || duration <= 0)
            {
                MessageBox.Show("Введите корректную длительность в секундах (целое число больше 0).",
                    "Проверка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!(CmbGenre.SelectedValue is int genreId) || !(CmbType.SelectedValue is int typeId))
            {
                MessageBox.Show("Выберите жанр и тип контента.", "Проверка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(coverUrl) &&
                (!Uri.TryCreate(coverUrl, UriKind.Absolute, out Uri validUri) ||
                 (validUri.Scheme != Uri.UriSchemeHttp && validUri.Scheme != Uri.UriSchemeHttps)))
            {
                MessageBox.Show("Ссылка на фото должна начинаться с http:// или https://.",
                    "Проверка ссылки", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string status = (CmbStatus.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "На модерации";

            try
            {
                string valueToSave = string.IsNullOrEmpty(coverUrl) ? null : coverUrl;

                if (_isNew)
                {
                    int creatorId = Core.CurrentUser?.UserId ?? 1;
                    var newContent = new MediaContent
                    {
                        Title = title,
                        AuthorName = author,
                        CreatorUserId = creatorId,
                        ContentTypeId = typeId,
                        GenreId = genreId,
                        DurationSeconds = duration,
                        ReleaseDate = DateTime.Today,
                        AgeRating = 16,
                        CoverUrl = valueToSave,
                        ModerationStatus = status,
                        PlaysCount = 0
                    };

                    Core.Context.MediaContent.Add(newContent);
                }
                else
                {
                    _currentItem.Title = title;
                    _currentItem.AuthorName = author;
                    _currentItem.DurationSeconds = duration;
                    _currentItem.GenreId = genreId;
                    _currentItem.ContentTypeId = typeId;
                    _currentItem.ModerationStatus = status;
                    _currentItem.CoverUrl = valueToSave;
                }

                Core.Context.SaveChanges();
                _mainWindow.SetStatus("Контент и ссылка на фото сохранены в базе данных.");
                _mainWindow.MainFrame.Navigate(new ContentPage(_mainWindow));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении в базу данных: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.MainFrame.Navigate(new ContentPage(_mainWindow));
        }
    }
}