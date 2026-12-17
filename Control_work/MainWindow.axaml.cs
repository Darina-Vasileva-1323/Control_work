using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Control_work;

public partial class MainWindow : Window
{
public MainWindow()
{
InitializeComponent();
}

private void Calculate_Click(object? sender, RoutedEventArgs e)
{
int five = 0, four = 0, three = 0, two = 0;

foreach (char c in InputGrades.Text ?? "")
{
if (c == '5') five++;
else if (c == '4') four++;
else if (c == '3') three++;
else if (c == '2') two++;
else if (c != ' ' && c != ',')
{
ShowError($"Недопустимый символ «{c}». Вводите только оценки 2, 3, 4 и 5.");
return;
}
}

int total = five + four + three + two;
if (total == 0)
{
ShowError("Введите хотя бы одну оценку.");
return;
}

string result;
if (AverageRadio.IsChecked == true)
{
double average = (5.0 * five + 4 * four + 3 * three + 2 * two) / total;
result = $"Средний балл: {average:F2}";
}
else if (AbsoluteRadio.IsChecked == true)
{
double absolute = 100.0 * (five + four + three) / total;
result = $"Абсолютная успеваемость: {absolute:F1} %";
}
else if (CountRadio.IsChecked == true)
{
result = $"Оценок «5»: {five}\nОценок «4»: {four}\nОценок «3»: {three}\nОценок «2»: {two}";
}
else
{
double quality = 100.0 * (five + four) / total;
result = $"Качественная успеваемость: {quality:F1} %";
}

if (TotalCheck.IsChecked == true)
{
result += $"\nВсего работ: {total}";
}
ShowResult(result);
}

private void ShowResult(string text)
{
ResultText.Text = text;
StatusBar.Text = "Расчёт выполнен";
}

private void ShowError(string text)
{
ResultText.Text = text;
StatusBar.Text = "Ошибка ввода";
}

private void Clear_Click(object? sender, RoutedEventArgs e)
{
InputGrades.Text = "";
ResultText.Text = "";
StatusBar.Text = "Введите данные";
}

private void Exit_Click(object? sender, RoutedEventArgs e)
{
Close();
}
}
