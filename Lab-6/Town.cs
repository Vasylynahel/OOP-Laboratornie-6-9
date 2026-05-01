using System;
using System.Globalization;

namespace Lab06_2
{
    // Клас об'єкта 'місто'
    public class Town
    {
        public string Name;
        public string Country;
        public string Region;
        public int Population;
        public double YearIncome;
        public double Square;
        public bool HasPort;
        public bool HasAirport;

        // Захист від ділення на нуль
        public double GetYearIncomePerInhabitant()
        {
            if (Population == 0) return 0;
            return YearIncome / Population;
        }

        // Серіалізація в CSV з роздільником '|'
        public string ToFileLine()
        {
            return string.Format(CultureInfo.InvariantCulture,
                "{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}",
                Name, Country, Region, Population,
                YearIncome, Square, HasPort, HasAirport);
        }

        // Десеріалізація з рядка файлу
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
