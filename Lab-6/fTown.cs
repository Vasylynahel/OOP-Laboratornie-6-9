using System;
using System.Globalization;
using System.Windows.Forms;

namespace Lab06_2
{
    public partial class fTown : Form
    {
        public Town TheTown;

        public fTown(Town t)
        {
            TheTown = t;
            InitializeComponent();
        }

        // Валідація і збереження даних
        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                // Обов'язкові поля
                if (string.IsNullOrWhiteSpace(tbName.Text))
                    throw new ArgumentException("Введіть назву міста");
                if (string.IsNullOrWhiteSpace(tbCountry.Text))
                    throw new ArgumentException("Введіть країну");

                // Парсинг числових полів
                int population = ParseInt(tbPopulation.Text, "Кількість мешканців");
                if (population <= 0)
                    throw new ArgumentException("Кількість мешканців має бути додатнім числом");

                double yearIncome = ParseDouble(tbYearIncome.Text, "Річний дохід");
                if (yearIncome < 0)
                    throw new ArgumentException("Річний дохід не може бути від'ємним");

                double square = ParseDouble(tbSquare.Text, "Площа");
                if (square <= 0)
                    throw new ArgumentException("Площа має бути додатнім числом");

                TheTown.Name = tbName.Text.Trim();
                TheTown.Country = tbCountry.Text.Trim();
                TheTown.Region = tbRegion.Text.Trim();
                TheTown.Population = population;
                TheTown.YearIncome = yearIncome;
                TheTown.Square = square;
                TheTown.HasPort = chbHasPort.Checked;
                TheTown.HasAirport = chbHasAirport.Checked;

                DialogResult = DialogResult.OK;
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Помилка формату: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Непередбачена помилка: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ParseInt(string text, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new FormatException($"Поле '{fieldName}' порожнє");
            if (!int.TryParse(text.Trim(), out int val))
                throw new FormatException($"Поле '{fieldName}' містить некоректне число");
            return val;
        }

        // Підтримка і коми, і крапки
        private double ParseDouble(string text, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new FormatException($"Поле '{fieldName}' порожнє");
            string normalized = text.Trim().Replace(',', '.');
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
                throw new FormatException($"Поле '{fieldName}' містить некоректне число");
            return val;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void fTown_Load(object sender, EventArgs e)
        {
            if (TheTown != null && !string.IsNullOrEmpty(TheTown.Name))
            {
                tbName.Text = TheTown.Name;
                tbCountry.Text = TheTown.Country;
                tbRegion.Text = TheTown.Region;
                tbPopulation.Text = TheTown.Population.ToString();
                tbYearIncome.Text = TheTown.YearIncome.ToString("0.00");
                tbSquare.Text = TheTown.Square.ToString("0.000");
                chbHasPort.Checked = TheTown.HasPort;
                chbHasAirport.Checked = TheTown.HasAirport;
            }
        }
    }
}
