using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace Control_work;

public partial class SettingsWindow : Window
{
    public const string Lavender = "#F7F7FD";
    public const string Mint = "#f5fffa";
    public const string Pink = "#fcf5ff";

    public SettingsWindow()
    {
        InitializeComponent();
    }

    public string SelectedColor =>
        MintRadio.IsChecked == true ? Mint :
        PinkRadio.IsChecked == true ? Pink : Lavender;

    public bool IsDark => DarkRadio.IsChecked == true;

    // Для тёмной темы берём тёмный оттенок выбранного цвета
    public static string GetBackground(string color, bool dark)
    {
        if (!dark) return color;
        if (color == Mint) return "#005161";
        if (color == Pink) return "#61005e";
        return "#270061";
    }

    // Показывает в окне текущие настройки
    public void SetValues(string color, bool dark)
    {
        MintRadio.IsChecked = color == Mint;
        PinkRadio.IsChecked = color == Pink;
        LavenderRadio.IsChecked = color != Mint && color != Pink;
        DarkRadio.IsChecked = dark;
        LightRadio.IsChecked = !dark;
        RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light;
    }

    private void Apply_Click(object? sender, RoutedEventArgs e) => Close(true);

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}
