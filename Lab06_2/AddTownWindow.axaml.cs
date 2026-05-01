using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Lab06_2;

public partial class AddTownWindow : Window
{
    private readonly Town _theTown;
    private TextBox _nameTextBox = null!;
    private TextBox _countryTextBox = null!;
    private TextBox _regionTextBox = null!;
    private TextBox _populationTextBox = null!;
    private TextBox _yearIncomeTextBox = null!;
    private TextBox _squareTextBox = null!;
    private CheckBox _hasPortCheckBox = null!;
    private CheckBox _hasAirportCheckBox = null!;

    public AddTownWindow()
        : this(new Town())
    {
    }

    public AddTownWindow(Town town)
    {
        _theTown = town;
        InitializeComponent();
        BindControls();
        FillControlsFromTown();
    }

    private void BindControls()
    {
        _nameTextBox = this.FindControl<TextBox>("NameTextBox")
            ?? throw new InvalidOperationException("NameTextBox control was not found.");
        _countryTextBox = this.FindControl<TextBox>("CountryTextBox")
            ?? throw new InvalidOperationException("CountryTextBox control was not found.");
        _regionTextBox = this.FindControl<TextBox>("RegionTextBox")
            ?? throw new InvalidOperationException("RegionTextBox control was not found.");
        _populationTextBox = this.FindControl<TextBox>("PopulationTextBox")
            ?? throw new InvalidOperationException("PopulationTextBox control was not found.");
        _yearIncomeTextBox = this.FindControl<TextBox>("YearIncomeTextBox")
            ?? throw new InvalidOperationException("YearIncomeTextBox control was not found.");
        _squareTextBox = this.FindControl<TextBox>("SquareTextBox")
            ?? throw new InvalidOperationException("SquareTextBox control was not found.");
        _hasPortCheckBox = this.FindControl<CheckBox>("HasPortCheckBox")
            ?? throw new InvalidOperationException("HasPortCheckBox control was not found.");
        _hasAirportCheckBox = this.FindControl<CheckBox>("HasAirportCheckBox")
            ?? throw new InvalidOperationException("HasAirportCheckBox control was not found.");
    }

    private void FillControlsFromTown()
    {
        _nameTextBox.Text = _theTown.Name;
        _countryTextBox.Text = _theTown.Country;
        _regionTextBox.Text = _theTown.Region;
        _populationTextBox.Text = _theTown.Population.ToString(CultureInfo.InvariantCulture);
        _yearIncomeTextBox.Text = _theTown.YearIncome.ToString("0.00", CultureInfo.InvariantCulture);
        _squareTextBox.Text = _theTown.Square.ToString("0.000", CultureInfo.InvariantCulture);
        _hasPortCheckBox.IsChecked = _theTown.HasPort;
        _hasAirportCheckBox.IsChecked = _theTown.HasAirport;
    }

    private async void OnOkClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            _theTown.Name = ReadRequiredText(_nameTextBox.Text, "Назва міста");
            _theTown.Country = ReadRequiredText(_countryTextBox.Text, "Країна");
            _theTown.Region = ReadRequiredText(_regionTextBox.Text, "Регіон");
            _theTown.Population = ParsePositiveInt(_populationTextBox.Text, "Кількість мешканців");
            _theTown.YearIncome = ParseNonNegativeDouble(_yearIncomeTextBox.Text, "Річний дохід");
            _theTown.Square = ParsePositiveDouble(_squareTextBox.Text, "Площа");
            _theTown.HasPort = _hasPortCheckBox.IsChecked == true;
            _theTown.HasAirport = _hasAirportCheckBox.IsChecked == true;

            Close(true);
        }
        catch (TownValidationException ex)
        {
            MessageWindow dialog = new("Помилка вводу", ex.Message, false);
            await dialog.ShowDialog<bool?>(this);
        }
        catch (Exception ex)
        {
            MessageWindow dialog = new("Помилка вводу", $"Перевірте введені дані: {ex.Message}", false);
            await dialog.ShowDialog<bool?>(this);
        }
        finally
        {
            // Блок finally залишено відповідно до вимог завдання.
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }

    private static string ReadRequiredText(string? value, string fieldName)
    {
        string trimmed = value?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new TownValidationException($"Поле \"{fieldName}\" не може бути порожнім.");
        }

        return trimmed;
    }

    private static int ParsePositiveInt(string? value, string fieldName)
    {
        try
        {
            int parsed = int.Parse(value?.Trim() ?? string.Empty, CultureInfo.InvariantCulture);
            if (parsed <= 0)
            {
                throw new TownValidationException($"Поле \"{fieldName}\" має бути більше 0.");
            }

            return parsed;
        }
        catch (FormatException ex)
        {
            throw new TownValidationException($"Поле \"{fieldName}\" має містити ціле число.", ex);
        }
    }

    private static double ParseNonNegativeDouble(string? value, string fieldName)
    {
        try
        {
            double parsed = double.Parse(value?.Trim() ?? string.Empty, CultureInfo.InvariantCulture);
            if (parsed < 0)
            {
                throw new TownValidationException($"Поле \"{fieldName}\" не може бути від'ємним.");
            }

            return parsed;
        }
        catch (FormatException ex)
        {
            throw new TownValidationException($"Поле \"{fieldName}\" має містити число.", ex);
        }
    }

    private static double ParsePositiveDouble(string? value, string fieldName)
    {
        double parsed = ParseNonNegativeDouble(value, fieldName);
        if (parsed <= 0)
        {
            throw new TownValidationException($"Поле \"{fieldName}\" має бути більше 0.");
        }

        return parsed;
    }
}
