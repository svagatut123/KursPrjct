using Microsoft.Win32;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace StreamingPlatformApp.pages
{
    public class ContentReportRow
    {
        public string Название { get; set; }
        public string Автор { get; set; }
        public string Жанр { get; set; }
        public string Статус { get; set; }
        public int Прослушиваний { get; set; }
        public int ДлительностьСек { get; set; }
    }

    public partial class ReportsPage : Page
    {
        private readonly MainWindow _mainWindow;
        private List<ContentReportRow> _reportRows = new List<ContentReportRow>();

        public ReportsPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            BuildReport();
        }

        private void BuildReport()
        {
            _reportRows = Core.Context.MediaContent
                .OrderByDescending(m => m.PlaysCount)
                .Select(m => new ContentReportRow
                {
                    Название = m.Title,
                    Автор = m.AuthorName,
                    Жанр = m.Genres.GenreName,
                    Статус = m.ModerationStatus,
                    Прослушиваний = m.PlaysCount,
                    ДлительностьСек = m.DurationSeconds
                })
                .ToList();

            GridReport.ItemsSource = _reportRows;
            _mainWindow.SetStatus($"Сформирован отчёт по {_reportRows.Count} позициям.");
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            BuildReport();
        }

        private void BtnExportCsv_Click(object sender, RoutedEventArgs e)
        {
            if (_reportRows == null || _reportRows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dlg = new SaveFileDialog
            {
                Title = "Сохранить отчёт",
                Filter = "CSV файл (*.csv)|*.csv",
                FileName = "Report_MediaContent.csv"
            };

            if (dlg.ShowDialog() == true)
            {
                var sb = new StringBuilder();
                sb.AppendLine("Название;Автор;Жанр;Статус;Прослушиваний;ДлительностьСек");
                foreach (var r in _reportRows)
                {
                    sb.AppendLine($"\"{r.Название}\";\"{r.Автор}\";\"{r.Жанр}\";\"{r.Статус}\";{r.Прослушиваний};{r.ДлительностьСек}");
                }

                File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
                _mainWindow.SetStatus($"Отчёт сохранён: {dlg.FileName}");
            }
        }
    }
}