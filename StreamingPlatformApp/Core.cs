namespace StreamingPlatformApp
{
    /// <summary>
    /// Глобальный класс доступа к контексту Entity Framework и состоянию сеанса.
    /// </summary>
    internal class Core
    {
        public static StreamingPlatformDBEntities Context = new StreamingPlatformDBEntities();

        public static Users CurrentUser { get; set; }

        public static bool IsDarkTheme { get; set; } = true;
    }
}