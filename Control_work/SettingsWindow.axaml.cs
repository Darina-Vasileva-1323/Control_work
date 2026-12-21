using Avalonia.Controls;
using Avalonia.Interactivity;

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

    public double SelectedWidth =>
        NarrowRadio.IsChecked == true ? 700 :
        WideRadio.IsChecked == true ? 1000 : 800;

    // Показывает в окне текущие настройки
    public void SetValues(string color, double width)
    {
        MintRadio.IsChecked = color == Mint;
        PinkRadio.IsChecked = color == Pink;
        LavenderRadio.IsChecked = color != Mint && color != Pink;
        NarrowRadio.IsChecked = width < 750;
        WideRadio.IsChecked = width > 900;
        NormalRadio.IsChecked = width >= 750 && width <= 900;
    }

    private void Apply_Click(object? sender, RoutedEventArgs e) => Close(true);

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}