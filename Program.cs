using System;
using System.Globalization;

namespace Pr5_Task1
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Ввод массы и роста (с проверкой)
            double weight = ReadDouble("Введите массу тела, кг (20-300): ", 20, 300);
            double height = ReadDouble("Введите рост, см (100-250): ", 100, 250);

            // 2. Расчет ИМТ и определение категории выполняют отдельные методы
            double bmi = CalculateBmi(weight, height);
            string category = GetBmiCategory(bmi);

            // 3. Вывод результата
            Console.WriteLine("ИМТ: " + bmi.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Категория: " + category);
            Console.ReadKey();
        }

        // Индекс массы тела: масса (кг) / рост (м) в квадрате
        static double CalculateBmi(double weightKg, double heightCm)
        {
            double heightM = heightCm / 100;
            return weightKg / (heightM * heightM);
        }

        // Текстовая категория по значению ИМТ
        static string GetBmiCategory(double bmi)
        {
            if (bmi < 16)
            {
                return "Выраженный дефицит массы тела";
            }
            if (bmi < 18.5)
            {
                return "Недостаточная масса тела";
            }
            if (bmi < 25)
            {
                return "Норма";
            }
            if (bmi < 30)
            {
                return "Избыточная масса тела";
            }
            if (bmi < 35)
            {
                return "Ожирение I степени";
            }
            if (bmi < 40)
            {
                return "Ожирение II степени";
            }
            return "Ожирение III степени";
        }

        // Ввод вещественного числа из заданного диапазона (допускается запятая или точка)
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();
                if (text != null)
                {
                    text = text.Trim().Replace(',', '.');
                }
                if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine(string.Format(CultureInfo.InvariantCulture,
                    "Ошибка: введите число от {0} до {1}", min, max));
            }
        }
    }
}