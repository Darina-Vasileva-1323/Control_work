using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Control_work;

public partial class MainWindow : Window
{
    private string backColor = SettingsWindow.Lavender;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Average_Click(object? sender, RoutedEventArgs e)
    {
        if (!ReadGrades(out int five, out int four, out int three, out int two))
        {
            return;
        }
        int total = five + four + three + two;

        double average = (5.0 * five + 4 * four + 3 * three + 2 * two) / total;

        string result = "Средний балл: " + average.ToString("F2");
        ShowResult(AddTotal(result, total));
    }

    private void Absolute_Click(object? sender, RoutedEventArgs e)
    {
        if (!ReadGrades(out int five, out int four, out int three, out int two))
        {
            return;
        }
        int total = five + four + three + two;

        double absolute = 100.0 * (five + four + three) / total;

        string result = "Абсолютная успеваемость: " + absolute.ToString("F1") + " %";
        ShowResult(AddTotal(result, total));
    }

    private void Quality_Click(object? sender, RoutedEventArgs e)
    {
        if (!ReadGrades(out int five, out int four, out int three, out int two))
        {
            return;
        }
        int total = five + four + three + two;

        double quality = 100.0 * (five + four) / total;

        string result = "Качественная успеваемость: " + quality.ToString("F1") + " %";
        ShowResult(AddTotal(result, total));
    }

    // Читает количество оценок из четырёх полей и проверяет ввод.
    private bool ReadGrades(out int five, out int four, out int three, out int two)
    {
        five = 0;
        four = 0;
        three = 0;
        two = 0;

        if (!TryReadCount(InputFive, "5", out five)) return false;
        if (!TryReadCount(InputFour, "4", out four)) return false;
        if (!TryReadCount(InputThree, "3", out three)) return false;
        if (!TryReadCount(InputTwo, "2", out two)) return false;

        if (five + four + three + two == 0)
        {
            ShowError("Введите хотя бы одну оценку.");
            return false;
        }

        return true;
    }

    // Читает одно неотрицательное целое из поля; пустое поле = 0.
    private bool TryReadCount(TextBox box, string grade, out int count)
    {
        count = 0;
        string text = (box.Text ?? "").Trim();

        if (text.Length == 0)
        {
            return true;
        }

        if (!int.TryParse(text, out count) || count < 0)
        {
            count = 0;
            ShowError("Для оценки «" + grade + "» введите целое неотрицательное число.");
            return false;
        }

        return true;
    }

    private string AddTotal(string result, int total)
    {
        if (TotalCheck.IsChecked == true)
        {
            result += "\nВсего работ: " + total;
        }
        return result;
    }

    private void ShowResult(string result)
    {
        ResultText.Text = result;
        StatusBar.Text = "Расчёт выполнен";
    }

    private void ShowError(string message)
    {
        ResultText.Text = message;
        StatusBar.Text = "Ошибка ввода";
    }

    private async void Settings_Click(object? sender, RoutedEventArgs e)
    {
        var settings = new SettingsWindow();
        settings.SetValues(backColor, Width);

        if (await settings.ShowDialog<bool>(this))
        {
            backColor = settings.SelectedColor;
            Background = Brush.Parse(backColor);
            Width = settings.SelectedWidth;
        }
    }
}