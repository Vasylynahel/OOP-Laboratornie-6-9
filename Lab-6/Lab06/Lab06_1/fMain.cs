using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace Lab06_1
{
    public partial class fMain : Form
    {
        public fMain()
        {
            InitializeComponent();
        }

        // Обробник кнопки "Розрахувати"
        // Будує таблицю значень функції f(x1, x2) = x1 + x2
        // з підсумковим рядком і стовпцем (суми та середні значення)
        private void btnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                // Зчитуємо параметри з текстових полів
                // CultureInfo.InvariantCulture - щоб коректно парсити крапку як роздільник
                double x1min = ParseDouble(tbx1min.Text, "X1min");
                double x1max = ParseDouble(tbx1max.Text, "X1max");
                double x2min = ParseDouble(tbx2min.Text, "X2min");
                double x2max = ParseDouble(tbx2max.Text, "X2max");
                double dx1 = ParseDouble(tbdx1.Text, "dX1");
                double dx2 = ParseDouble(tbdx2.Text, "dX2");

                // Перевірка коректності діапазонів
                if (x1max < x1min)
                    throw new ArgumentException("X1max повинно бути більше або рівне X1min");
                if (x2max < x2min)
                    throw new ArgumentException("X2max повинно бути більше або рівне X2min");
                if (dx1 <= 0 || dx2 <= 0)
                    throw new ArgumentException("Крок dX повинен бути додатнім числом");

                // Кількість основних рядків і стовпців (без підсумкових)
                int dataCols = (int)Math.Truncate((x2max - x2min) / dx2) + 1;
                int dataRows = (int)Math.Truncate((x1max - x1min) / dx1) + 1;

                // Додаємо ще один рядок і стовпець для підсумків (Сума/Середнє)
                gv.Rows.Clear();
                gv.Columns.Clear();
                gv.ColumnCount = dataCols + 2; // +2: для "Сума" і "Середнє"
                gv.RowCount = dataRows + 2;    // +2: для "Сума" і "Середнє"

                // Заголовки рядків - значення x1, потім "Сума", "Середнє"
                for (int i = 0; i < dataRows; i++)
                    gv.Rows[i].HeaderCell.Value = (x1min + i * dx1).ToString("0.000");
                gv.Rows[dataRows].HeaderCell.Value = "Сума";
                gv.Rows[dataRows + 1].HeaderCell.Value = "Середнє";

                // Заголовки стовпців - значення x2, потім "Сума", "Середнє"
                for (int j = 0; j < dataCols; j++)
                    gv.Columns[j].HeaderCell.Value = (x2min + j * dx2).ToString("0.000");
                gv.Columns[dataCols].HeaderCell.Value = "Сума";
                gv.Columns[dataCols + 1].HeaderCell.Value = "Середнє";

                // Двовимірний масив для зберігання результатів - потрібен для підрахунку сум
                double[,] data = new double[dataRows, dataCols];

                // Розрахунок значень функції f(x1, x2) = x1 + x2
                int rw = 0;
                double x1 = x1min;
                while (rw < dataRows)
                {
                    int cl = 0;
                    double x2 = x2min;
                    while (cl < dataCols)
                    {
                        double y = x1 + x2; // обчислення значення функції
                        data[rw, cl] = y;
                        gv.Rows[rw].Cells[cl].Value = y.ToString("0.000");
                        x2 += dx2;
                        cl++;
                    }
                    x1 += dx1;
                    rw++;
                }

                // Підсумки по рядках (сума і середнє в кінці кожного рядка)
                for (int i = 0; i < dataRows; i++)
                {
                    double rowSum = 0;
                    for (int j = 0; j < dataCols; j++)
                        rowSum += data[i, j];
                    gv.Rows[i].Cells[dataCols].Value = rowSum.ToString("0.000");
                    gv.Rows[i].Cells[dataCols + 1].Value = (rowSum / dataCols).ToString("0.000");
                }

                // Підсумки по стовпцях (сума і середнє в кінці кожного стовпця)
                for (int j = 0; j < dataCols; j++)
                {
                    double colSum = 0;
                    for (int i = 0; i < dataRows; i++)
                        colSum += data[i, j];
                    gv.Rows[dataRows].Cells[j].Value = colSum.ToString("0.000");
                    gv.Rows[dataRows + 1].Cells[j].Value = (colSum / dataRows).ToString("0.000");
                }

                // Загальна сума і середнє всієї таблиці (правий нижній кут)
                double totalSum = 0;
                for (int i = 0; i < dataRows; i++)
                    for (int j = 0; j < dataCols; j++)
                        totalSum += data[i, j];

                gv.Rows[dataRows].Cells[dataCols].Value = totalSum.ToString("0.000");
                gv.Rows[dataRows + 1].Cells[dataCols + 1].Value =
                    (totalSum / (dataRows * dataCols)).ToString("0.000");

                // Виділення підсумкових рядків/стовпців кольором для зручності
                for (int j = 0; j < gv.ColumnCount; j++)
                {
                    gv.Rows[dataRows].Cells[j].Style.BackColor = System.Drawing.Color.LightYellow;
                    gv.Rows[dataRows + 1].Cells[j].Style.BackColor = System.Drawing.Color.LightCyan;
                }
                for (int i = 0; i < gv.RowCount; i++)
                {
                    gv.Rows[i].Cells[dataCols].Style.BackColor = System.Drawing.Color.LightYellow;
                    gv.Rows[i].Cells[dataCols + 1].Style.BackColor = System.Drawing.Color.LightCyan;
                }
            }
            catch (FormatException ex)
            {
                // Виняток при некоректному форматі введених чисел
                MessageBox.Show("Помилка введення: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                // Виняток при некоректних параметрах
                MessageBox.Show(ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                // Загальний обробник для непередбачених винятків
                MessageBox.Show("Непередбачена помилка: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Допоміжний метод для парсингу double з нормальним повідомленням про помилку
        private double ParseDouble(string text, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new FormatException($"Поле '{fieldName}' порожнє");
            // Підтримуємо і кому, і крапку як роздільник
            text = text.Replace(',', '.');
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
                throw new FormatException($"Поле '{fieldName}' містить некоректне число");
            return val;
        }

        // Обробник кнопки "Очистити"
        // Очищує всі поля введення та таблицю
        private void btnClear_Click(object sender, EventArgs e)
        {
            tbx1min.Text = "";
            tbx1max.Text = "";
            tbx2min.Text = "";
            tbx2max.Text = "";
            tbdx1.Text = "";
            tbdx2.Text = "";
            gv.Rows.Clear();
            gv.Columns.Clear();
        }

        // Обробник кнопки "Вийти"
        // Запитує підтвердження перед закриттям
        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Закрити програму?", "Вихід з програми",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                Application.Exit();
        }

        // Обробник кнопки "Зберегти у файл"
        // Зберігає введені параметри і таблицю в текстовий файл
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (gv.RowCount == 0 || gv.ColumnCount == 0)
            {
                MessageBox.Show("Немає даних для збереження. Спочатку виконайте розрахунок.",
                    "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Текстові файли (*.txt)|*.txt|CSV файли (*.csv)|*.csv|Всі файли (*.*)|*.*";
                dlg.DefaultExt = "txt";
                dlg.FileName = "calculation_result";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Записуємо в файл параметри і всю таблицю
                        using (StreamWriter sw = new StreamWriter(dlg.FileName, false, System.Text.Encoding.UTF8))
                        {
                            // Перший блок: параметри (для зворотного завантаження)
                            sw.WriteLine("[PARAMS]");
                            sw.WriteLine($"x1min={tbx1min.Text}");
                            sw.WriteLine($"x1max={tbx1max.Text}");
                            sw.WriteLine($"dx1={tbdx1.Text}");
                            sw.WriteLine($"x2min={tbx2min.Text}");
                            sw.WriteLine($"x2max={tbx2max.Text}");
                            sw.WriteLine($"dx2={tbdx2.Text}");

                            // Другий блок: дані таблиці у форматі CSV
                            sw.WriteLine("[DATA]");
                            // Перший рядок - заголовки стовпців
                            sw.Write(";");
                            for (int j = 0; j < gv.ColumnCount; j++)
                                sw.Write(gv.Columns[j].HeaderCell.Value + ";");
                            sw.WriteLine();

                            // Самі рядки з даними
                            for (int i = 0; i < gv.RowCount; i++)
                            {
                                sw.Write(gv.Rows[i].HeaderCell.Value + ";");
                                for (int j = 0; j < gv.ColumnCount; j++)
                                    sw.Write((gv.Rows[i].Cells[j].Value ?? "") + ";");
                                sw.WriteLine();
                            }
                        }
                        MessageBox.Show("Дані успішно збережено!", "Успіх",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка збереження: " + ex.Message,
                            "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Обробник кнопки "Завантажити з файлу"
        // Зчитує параметри з файлу і виконує розрахунок
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Текстові файли (*.txt)|*.txt|Всі файли (*.*)|*.*";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Читаємо тільки секцію [PARAMS], оскільки таблицю можемо порахувати
                        string[] lines = File.ReadAllLines(dlg.FileName, System.Text.Encoding.UTF8);
                        bool inParams = false;
                        foreach (string line in lines)
                        {
                            if (line == "[PARAMS]") { inParams = true; continue; }
                            if (line == "[DATA]") { inParams = false; break; }
                            if (!inParams) continue;

                            // Парсимо рядки виду key=value
                            int eq = line.IndexOf('=');
                            if (eq < 0) continue;
                            string key = line.Substring(0, eq);
                            string val = line.Substring(eq + 1);
                            switch (key)
                            {
                                case "x1min": tbx1min.Text = val; break;
                                case "x1max": tbx1max.Text = val; break;
                                case "dx1": tbdx1.Text = val; break;
                                case "x2min": tbx2min.Text = val; break;
                                case "x2max": tbx2max.Text = val; break;
                                case "dx2": tbdx2.Text = val; break;
                            }
                        }

                        // Автоматично виконуємо розрахунок з завантаженими параметрами
                        btnCalc_Click(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка читання файлу: " + ex.Message,
                            "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
