using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab06_2
{
    public partial class fMain : Form
    {
        // Список усіх доданих міст - зберігається в пам'яті
        // потрібен, щоб при збереженні у файл мати повну інформацію про об'єкти
        private List<Town> towns = new List<Town>();

        public fMain()
        {
            InitializeComponent();
        }

        // Обробник кнопки "Додати місто"
        // Створює нове порожнє місто, відкриває діалогове вікно введення
        // і, якщо користувач натиснув Ok, додає місто до списку
        private void btnAddTown_Click(object sender, EventArgs e)
        {
            try
            {
                Town town = new Town();
                fTown ft = new fTown(town);

                // ShowDialog() відображає форму як модальне діалогове вікно
                // повертає DialogResult з кнопки, на яку натиснув користувач
                if (ft.ShowDialog() == DialogResult.OK)
                {
                    towns.Add(town);
                    RefreshDisplay();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при додаванні міста: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Перебудовує текст у tbTownsInfo на основі поточного списку міст
        // Викликається після додавання, видалення або завантаження з файлу
        private void RefreshDisplay()
        {
            StringBuilder sb = new StringBuilder();
            foreach (Town t in towns)
            {
                sb.AppendLine(t.ToDisplayString());
            }
            tbTownsInfo.Text = sb.ToString();
        }

        // Обробник кнопки "Закрити"
        // Запитує підтвердження перед виходом
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Припинити роботу застосунку?", "Припинити роботу",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        // Обробник кнопки "Зберегти у файл"
        // Записує всі міста зі списку в текстовий файл
        // Кожне місто - окремий рядок у форматі CSV
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (towns.Count == 0)
            {
                MessageBox.Show("Список міст порожній. Немає чого зберігати.",
                    "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Текстові файли (*.txt)|*.txt|Всі файли (*.*)|*.*";
                dlg.DefaultExt = "txt";
                dlg.FileName = "towns";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // StreamWriter з UTF-8, щоб коректно зберігати кирилицю
                        using (StreamWriter sw = new StreamWriter(dlg.FileName, false, Encoding.UTF8))
                        {
                            foreach (Town t in towns)
                            {
                                sw.WriteLine(t.ToFileLine());
                            }
                        }
                        MessageBox.Show($"Збережено {towns.Count} міст(а).",
                            "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        // Читає міста з текстового файлу і додає до списку
        // Якщо в списку вже є міста - запитує, чи замінити їх
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Текстові файли (*.txt)|*.txt|Всі файли (*.*)|*.*";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Якщо вже є міста, питаємо що робити: замінити чи додати
                        bool replace = true;
                        if (towns.Count > 0)
                        {
                            DialogResult res = MessageBox.Show(
                                "У списку вже є міста. Очистити перед завантаженням?\n" +
                                "Так - замінити, Ні - додати до існуючих, Скасувати - не завантажувати",
                                "Завантаження", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                            if (res == DialogResult.Cancel) return;
                            replace = (res == DialogResult.Yes);
                        }

                        if (replace) towns.Clear();

                        // Читаємо всі рядки і парсимо кожен
                        string[] lines = File.ReadAllLines(dlg.FileName, Encoding.UTF8);
                        int loadedCount = 0;
                        int errorCount = 0;

                        foreach (string line in lines)
                        {
                            if (string.IsNullOrWhiteSpace(line)) continue;
                            try
                            {
                                Town t = Town.FromFileLine(line);
                                towns.Add(t);
                                loadedCount++;
                            }
                            catch
                            {
                                // Якщо рядок некоректний - просто пропускаємо
                                errorCount++;
                            }
                        }

                        RefreshDisplay();

                        string msg = $"Завантажено: {loadedCount} міст(а).";
                        if (errorCount > 0) msg += $"\nПропущено через помилки: {errorCount}";
                        MessageBox.Show(msg, "Результат завантаження",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка читання файлу: " + ex.Message,
                            "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Обробник кнопки "Очистити список"
        // Видаляє всі міста зі списку після підтвердження
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (towns.Count == 0) return;

            if (MessageBox.Show("Видалити всі міста зі списку?", "Очистити",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                towns.Clear();
                tbTownsInfo.Text = "";
            }
        }
    }
}
