using System;
using System.Windows;

namespace StreamingPlatformApp
{
    public partial class App : Application
    {
        private static ResourceDictionary _themeDict;

        /// <summary>
        /// Переключает словарь темы из папки Themes без создания отдельного проекта.
        /// </summary>
        public static void ApplyTheme(bool isDark)
        {
            Core.IsDarkTheme = isDark;

            string path = isDark ? "Themes/DarkTheme.xaml" : "Themes/LightTheme.xaml";
            var newTheme = new ResourceDictionary
            {
                Source = new Uri(path, UriKind.Relative)
            };

            if (_themeDict != null && Current.Resources.MergedDictionaries.Contains(_themeDict))
            {
                Current.Resources.MergedDictionaries.Remove(_themeDict);
            }
            else if (Current.Resources.MergedDictionaries.Count > 0)
            {
                Current.Resources.MergedDictionaries.RemoveAt(0);
            }

            Current.Resources.MergedDictionaries.Insert(0, newTheme);
            _themeDict = newTheme;
        }
    }
}