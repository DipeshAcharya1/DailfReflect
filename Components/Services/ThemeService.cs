namespace DailyReflect.Components.Services
{
    public class ThemeService
    {
        public event Action? OnThemeChanged;

        private string _currentTheme = "light"; // default

        public string CurrentTheme => _currentTheme;

        public void ToggleTheme()
        {
            _currentTheme = _currentTheme == "light" ? "dark" : "light";
            OnThemeChanged?.Invoke();
        }

        public void SetTheme(string theme)
        {
            _currentTheme = theme;
            OnThemeChanged?.Invoke();
        }
    }
}
