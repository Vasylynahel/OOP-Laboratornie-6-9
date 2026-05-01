using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Lab06_Avalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Calc_Click(object? sender, RoutedEventArgs e)
    {
        tbStatus.Text = "";

        // Використання try-catch-finally для обробки винятків
        try
        {
            // Замість TryReadInputs використовуємо пряме читання з Parse
            // double.Parse генерує виняток, якщо формат даних невірний
            double x1min = ParseDouble(tbx1min.Text);
            double x1max = ParseDouble(tbx1max.Text);
            double x2min = ParseDouble(tbx2min.Text);
            double x2max = ParseDouble(tbx2max.Text);
            double dx1 = ParseDouble(tbdx1.Text);
            double dx2 = ParseDouble(tbdx2.Text);

            // Логічна перевірка параметрів
            if (dx1 <= 0 || dx2 <= 0)
            {
                // Можна генерувати власний виняток для уніфікації обробки
                throw new ArgumentException("Кроки повинні бути більше 0");
            }

            if (x1max < x1min || x2max < x2min)
            {
                throw new ArgumentException("Невірні межі діапазону");
            }

            int rowCount = (int)Math.Truncate((x1max - x1min) / dx1) + 1;
            int colCount = (int)Math.Truncate((x2max - x2min) / dx2) + 1;

            var data = new List<List<string>>();

            for (int r = 0; r < rowCount; r++)
            {
                double x1 = x1min + r * dx1;
                var row = new List<string> { x1.ToString("0.000") };

                for (int c = 0; c < colCount; c++)
                {
                    double x2 = x2min + c * dx2;
                    double y = x1 + x2;
                    row.Add(y.ToString("0.000"));
                }
                data.Add(row);
            }

            grid.Columns.Clear();
            grid.Columns.Add(new DataGridTextColumn { Header = "X1", Binding = new Avalonia.Data.Binding("[0]") });

            for (int c = 0; c < colCount; c++)
            {
                double x2 = x2min + c * dx2;
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = x2.ToString("0.000"),
                    Binding = new Avalonia.Data.Binding($"[{c + 1}]")
                });
            }

            grid.ItemsSource = data;
            tbStatus.Text = "Таблицю побудовано успішно.";
        }
        catch (FormatException)
        {
            // Перехоплення помилки, якщо введено не число
            tbStatus.Text = "Помилка: Введено некоректний формат числа!";
        }
        catch (ArgumentException ex)
        {
            // Перехоплення логічних помилок (крок <= 0 тощо)
            tbStatus.Text = $"Помилка даних: {ex.Message}";
        }
        catch (Exception ex)
        {
            // Перехоплення будь-яких інших непередбачених помилок
            tbStatus.Text = $"Сталася невідома помилка: {ex.Message}";
        }
        finally
        {
            // Секція, що виконується завжди[cite: 1]
            // Наприклад, можна зафіксувати час спроби розрахунку в консолі
            System.Diagnostics.Debug.WriteLine("Спроба розрахунку завершена.");
        }
    }

    // Допоміжний метод для парсингу, який може викидати винятки
    private double ParseDouble(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new FormatException("Поле не може бути порожнім");

        // Пробуємо парсити з урахуванням різних культур
        try {
            return double.Parse(text, CultureInfo.CurrentCulture);
        } catch {
            return double.Parse(text, CultureInfo.InvariantCulture);
        }
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        tbx1min.Text = tbx1max.Text = tbx2min.Text = tbx2max.Text = tbdx1.Text = tbdx2.Text = "";
        tbStatus.Text = "";
        grid.ItemsSource = null;
    }

    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}