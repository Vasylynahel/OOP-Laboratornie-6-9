using System.Globalization;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace Lab06_2;

public partial class MainWindow : Window
{
    private readonly List<Town> _towns = [];
    private TextBox _townsInfoTextBox = null!;

    public MainWindow()
    {
        InitializeComponent();
        _townsInfoTextBox = this.FindControl<TextBox>("TownsInfoTextBox")
            ?? throw new InvalidOperationException("TownsInfoTextBox control was not found.");
    }

    private async void OnAddTownClick(object? sender, RoutedEventArgs e)
    {
        Town town = new();
        AddTownWindow addTownWindow = new(town);

        bool? result = await addTownWindow.ShowDialog<bool?>(this);
        if (result == true)
        {
            _towns.Add(town);
            RebuildTownInfo();
        }
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        string operation = "збереження";
        try
        {
            FilePickerSaveOptions options = new()
            {
                Title = "Зберегти дані",
                SuggestedFileName = "towns.txt",
                FileTypeChoices =
                [
                    new FilePickerFileType("Текстові файли")
                    {
                        Patterns = ["*.txt"]
                    }
                ]
            };

            IStorageFile? file = await StorageProvider.SaveFilePickerAsync(options);
            if (file is null)
            {
                return;
            }

            string? path = file.Path.LocalPath;
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new InvalidOperationException("Не вдалося визначити шлях до файлу.");
            }

            using StreamWriter sw = new(path, false, Encoding.UTF8);
            foreach (Town town in _towns)
            {
                sw.WriteLine(
                    $"{town.Name};{town.Country};{town.Region};{town.Population};{town.YearIncome.ToString(CultureInfo.InvariantCulture)};" +
                    $"{town.Square.ToString(CultureInfo.InvariantCulture)};{town.HasPort};{town.HasAirport}");
            }
        }
        catch (Exception ex)
        {
            await ShowMessageAsync("Помилка", $"Помилка {operation}: {ex.Message}");
        }
        finally
        {
            operation = string.Empty;
        }
    }

    private async void OnLoadClick(object? sender, RoutedEventArgs e)
    {
        string operation = "завантаження";
        try
        {
            FilePickerOpenOptions options = new()
            {
                Title = "Завантажити дані",
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new FilePickerFileType("Текстові файли")
                    {
                        Patterns = ["*.txt"]
                    }
                ]
            };

            IReadOnlyList<IStorageFile> files = await StorageProvider.OpenFilePickerAsync(options);
            if (files.Count == 0)
            {
                return;
            }

            string? path = files[0].Path.LocalPath;
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new InvalidOperationException("Не вдалося визначити шлях до файлу.");
            }

            string[] lines = await File.ReadAllLinesAsync(path, Encoding.UTF8);
            _towns.Clear();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] p = line.Split(';');
                if (p.Length < 8)
                {
                    throw new FormatException("Некоректний формат рядка у файлі.");
                }

                Town town = new()
                {
                    Name = p[0],
                    Country = p[1],
                    Region = p[2],
                    Population = int.Parse(p[3], CultureInfo.InvariantCulture),
                    YearIncome = double.Parse(p[4], CultureInfo.InvariantCulture),
                    Square = double.Parse(p[5], CultureInfo.InvariantCulture),
                    HasPort = bool.Parse(p[6]),
                    HasAirport = bool.Parse(p[7])
                };
                _towns.Add(town);
            }

            RebuildTownInfo();
        }
        catch (Exception ex)
        {
            await ShowMessageAsync("Помилка", $"Помилка {operation}: {ex.Message}");
        }
        finally
        {
            operation = string.Empty;
        }
    }

    private async void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        bool close = await ConfirmAsync("Припинити роботу", "Припинити роботу застосунку?");
        if (close)
        {
            Close();
        }
    }

    private void RebuildTownInfo()
    {
        StringBuilder sb = new();
        foreach (Town town in _towns)
        {
            sb.AppendFormat(
                CultureInfo.CurrentCulture,
                "{0}, {1}, {2}. Мешканців: {3}. Річний дохід: {4:0.00} грн. Площа: {5:0.000} кв. км. [{6} | {7}] | Річний дохід на мешканця: {8:0.00} грн{9}",
                town.Name,
                town.Country,
                town.Region,
                town.Population,
                town.YearIncome,
                town.Square,
                town.HasPort ? "Є порт" : "Немає порта",
                town.HasAirport ? "Є аеропорт" : "Немає аеропорта",
                town.GetYearIncomePerInhabitant(),
                Environment.NewLine);
        }

        _townsInfoTextBox.Text = sb.ToString();
    }

    private async Task<bool> ConfirmAsync(string title, string message)
    {
        MessageWindow dialog = new(title, message, true);
        bool? result = await dialog.ShowDialog<bool?>(this);
        return result == true;
    }

    private async Task ShowMessageAsync(string title, string message)
    {
        MessageWindow dialog = new(title, message, false);
        await dialog.ShowDialog<bool?>(this);
    }
}
