using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace Control_work;

public partial class MainWindow : Window
{
    private string backColor = SettingsWindow.Lavender;

    public MainWindow()
    {
        InitializeComponent();
    }

    // Кнопка и пункт меню «Средний балл» (общий обработчик)
    private void Average_Click(object? sender, RoutedEventArgs e)
    {
        // 1. Читаем данные из полей
        if (!ReadGrades(out int five, out int four, out int three, out int two))
        {
            return;
        }
        int total = five + four + three + two;

        // 2. Считаем
        double average = (5.0 * five + 4 * four + 3 * three + 2 * two) / total;

        // 3. Выводим результат
        string result = "Средний балл: " + average.ToString("F2");
        ShowResult(AddTotal(result, total));
    }

    // Кнопка и пункт меню «Всего оценок»
    private void Total_Click(object? sender, RoutedEventArgs e)
    {
        // 1. Читаем данные из полей
        if (!ReadGrades(out int five, out int four, out int three, out int two))
        {
            return;
        }

        // 2. Считаем
        int total = five + four + three + two;

        // 3. Выводим результат
        string result = "Всего оценок: " + total +
                        "\nОценок «5»: " + five +
                        "\nОценок «4»: " + four +
                        "\nОценок «3»: " + three +
                        "\nОценок «2»: " + two;
        ShowResult(result);
    }

    // Кнопка и пункт меню «Абсолютная успеваемость»
    private void Absolute_Click(object? sender, RoutedEventArgs e)
    {
        // 1. Читаем данные из полей
        if (!ReadGrades(out int five, out int four, out int three, out int two))
        {
            return;
        }
        int total = five + four + three + two;

        // 2. Считаем: доля оценок без «2»
        double absolute = 100.0 * (five + four + three) / total;

        // 3. Выводим результат
        string result = "Абсолютная успеваемость: " + absolute.ToString("F1") + " %";
        ShowResult(AddTotal(result, total));
    }

    // Кнопка и пункт меню «Качественная успеваемость»
    private void Quality_Click(object? sender, RoutedEventArgs e)
    {
        // 1. Читаем данные из полей
        if (!ReadGrades(out int five, out int four, out int three, out int two))
        {
            return;
        }
        int total = five + four + three + two;

        // 2. Считаем: доля оценок «4» и «5»
        double quality = 100.0 * (five + four) / total;

        // 3. Выводим результат
        string result = "Качественная успеваемость: " + quality.ToString("F1") + " %";
        ShowResult(AddTotal(result, total));
    }

    // Читает строку оценок, проверяет её и считает каждую оценку.
    // Возвращает false, если ввод неверный (сообщение уже выведено).
    private bool ReadGrades(out int five, out int four, out int three, out int two)
    {
        five = 0;
        four = 0;
        three = 0;
        two = 0;

        string text = InputGrades.Text ?? "";

        if (string.IsNullOrWhiteSpace(text))
        {
            ShowError("Введите оценки.");
            return false;
        }

        foreach (char c in text)
        {
            if (c == '5') five++;
            else if (c == '4') four++;
            else if (c == '3') three++;
            else if (c == '2') two++;
            else if (c != ' ' && c != ',')
            {
                ShowError("Недопустимый символ «" + c + "». Вводите только оценки 2, 3, 4 и 5.");
                return false;
            }
        }

        if (five + four + three + two == 0)
        {
            ShowError("Введите хотя бы одну оценку.");
            return false;
        }

        return true;
    }

    // Если стоит флажок, добавляет к результату общее число работ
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

    // При ошибке старый результат стираем, чтобы он не выглядел как новый
    private void ShowError(string message)
    {
        ResultText.Text = message;
        StatusBar.Text = "Ошибка ввода";
    }

    // Вид → показать или скрыть панель инструментов
    private void Toolbar_Click(object? sender, RoutedEventArgs e)
    {
        if (ToolbarPanel.IsVisible)
        {
            ToolbarPanel.IsVisible = false;
            ToolbarMenuItem.Header = "Показать панель инструментов";
        }
        else
        {
            ToolbarPanel.IsVisible = true;
            ToolbarMenuItem.Header = "Скрыть панель инструментов";
        }
    }

    // Меню → Настройки → Параметры окна
    private async void Settings_Click(object? sender, RoutedEventArgs e)
    {
        var settings = new SettingsWindow();
        settings.SetValues(backColor, Width);

        // ShowDialog делает окно модальным; true возвращается по кнопке «Применить»
        if (await settings.ShowDialog<bool>(this))
        {
            backColor = settings.SelectedColor;
            Background = Brush.Parse(backColor);
            Width = settings.SelectedWidth;
        }
    }

    // Справка → О программе (небольшое диалоговое окно, создаётся в коде)
    private async void About_Click(object? sender, RoutedEventArgs e)
    {
        var text = new TextBlock
        {
            Text = "Анализ успеваемости по контрольной работе.\n" +
                   "Введите оценки одной строкой, например 45354523, выберите показатель " +
                   "и нажмите «Рассчитать».\n" +
                   "Автор: Васильева ____________, группа ________.",
            TextWrapping = TextWrapping.Wrap
        };

        var closeButton = new Button
        {
            Content = "Закрыть",
            HorizontalAlignment = HorizontalAlignment.Right
        };

        var panel = new StackPanel { Margin = new Thickness(20), Spacing = 15 };
        panel.Children.Add(text);
        panel.Children.Add(closeButton);

        var about = new Window
        {
            Title = "О программе",
            Width = 420,
            Height = 230,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = panel
        };

        closeButton.Click += (s, args) => about.Close();

        await about.ShowDialog(this);
    }

    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}