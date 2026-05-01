using System;
using System.Globalization;

namespace Lab06_2
{
    // Клас, що описує об'єкт "місто"
    // Містить основні характеристики та метод обчислення доходу на одного мешканця
    public class Town
    {
        public string Name;        // Назва міста
        public string Country;     // Країна
        public string Region;      // Регіон (область)
        public int Population;     // Кількість мешканців
        public double YearIncome;  // Річний дохід міста (грн)
        public double Square;      // Площа (кв. км)
        public bool HasPort;       // Чи має місто порт
        public bool HasAirport;    // Чи має місто аеропорт

        // Метод повертає річний дохід на одного мешканця
        // Захист від ділення на нуль
        public double GetYearIncomePerInhabitant()
        {
            if (Population == 0) return 0;
            return YearIncome / Population;
        }

        // Серіалізація об'єкта в один рядок CSV-формату для збереження у файлі
        // Роздільник - вертикальна риска "|", щоб уникнути конфлікту з комами в числах
        public string ToFileLine()
        {
            // Використовуємо InvariantCulture, щоб числа завжди писалися з крапкою
            return string.Format(CultureInfo.InvariantCulture,
                "{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}",
                Name, Country, Region, Population,
                YearIncome, Square, HasPort, HasAirport);
        }

        // Десеріалізація - створення об'єкта з рядка файлу
        // Якщо рядок некоректний, генеруємо виняток (буде оброблений у формі)
        public static Town FromFileLine(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length != 8)
                throw new FormatException("Некоректний формат рядка у файлі");

            return new Town
            {
                Name = parts[0],
                Country = parts[1],
                Region = parts[2],
                Population = int.Parse(parts[3], CultureInfo.InvariantCulture),
                YearIncome = double.Parse(parts[4], CultureInfo.InvariantCulture),
                Square = double.Parse(parts[5], CultureInfo.InvariantCulture),
                HasPort = bool.Parse(parts[6]),
                HasAirport = bool.Parse(parts[7])
            };
        }

        // Форматований рядок для відображення в головному вікні
        public string ToDisplayString()
        {
            return string.Format(
                "{0}, {1}, {2}. Мешканців: {3}. Річний дохід: {4:0.00} грн. " +
                "Площа: {5:0.000} кв. км. [{6} | {7}] | Річний дохід на мешканця: {8:0.00} грн",
                Name, Country, Region, Population,
                YearIncome, Square,
                HasPort ? "Є порт" : "Немає порта",
                HasAirport ? "Є аеропорт" : "Немає аеропорта",
                GetYearIncomePerInhabitant());
        }
    }
}
