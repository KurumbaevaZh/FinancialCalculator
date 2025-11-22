using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("ФИНАНСОВЫЙ КАЛЬКУЛЯТОР");
                Console.WriteLine("1. Расчет кредита");
                Console.WriteLine("2. Конвертер валют");
                Console.WriteLine("3. Калькулятор вкладов");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите опцию: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreditCalculator();
                        break;
                    case "2":
                        CurrencyConverter();
                        break;
                    case "3":
                        DepositCalculator();
                        break;
                    case "4":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CreditCalculator()
        {
            Console.Clear();
            Console.WriteLine("=== КРЕДИТНЫЙ КАЛЬКУЛЯТОР ===");

            try
            {
                Console.Write("Сумма кредита (руб): ");
                double amount = double.Parse(Console.ReadLine());

                Console.Write("Срок кредита (месяцев): ");
                int months = int.Parse(Console.ReadLine());

                Console.Write("Процентная ставка (% годовых): ");
                double rate = double.Parse(Console.ReadLine());

                if (amount <= 0 || months <= 0 || rate <= 0)
                {
                    Console.WriteLine("Ошибка: Все значения должны быть положительными!");
                    Console.ReadKey();
                    return;
                }

                double monthlyRate = rate / 100 / 12;
                double monthlyPayment = amount * (monthlyRate * Math.Pow(1 + monthlyRate, months)) /
                                      (Math.Pow(1 + monthlyRate, months) - 1);
                double totalPayment = monthlyPayment * months;
                double overpayment = totalPayment - amount;

                Console.WriteLine("\nРезультаты расчета:");
                Console.WriteLine($"Ежемесячный платеж: {monthlyPayment:F2} руб");
                Console.WriteLine($"Общая сумма выплат: {totalPayment:F2} руб");
                Console.WriteLine($"Переплата по кредиту: {overpayment:F2} руб");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Неверный формат данных!");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static void CurrencyConverter()
        {
            Console.Clear();
            Console.WriteLine("=== КОНВЕРТЕР ВАЛЮТ ===");

            double usdToRub = 90.0;
            double eurToRub = 98.5;
            double eurToUsd = 1.09;

            try
            {
                Console.WriteLine("Доступные валюты: RUB, USD, EUR");
                Console.Write("Исходная валюта: ");
                string fromCurrency = Console.ReadLine().ToUpper();

                Console.Write("Целевая валюта: ");
                string toCurrency = Console.ReadLine().ToUpper();

                Console.Write("Сумма для конвертации: ");
                double amount = double.Parse(Console.ReadLine());

                if (amount <= 0)
                {
                    Console.WriteLine("Ошибка: Сумма должна быть положительной!");
                    Console.ReadKey();
                    return;
                }

                double result = 0;

                if (fromCurrency == "USD" && toCurrency == "RUB")
                    result = amount * usdToRub;
                else if (fromCurrency == "EUR" && toCurrency == "RUB")
                    result = amount * eurToRub;
                else if (fromCurrency == "EUR" && toCurrency == "USD")
                    result = amount * eurToUsd;
                else if (fromCurrency == "RUB" && toCurrency == "USD")
                    result = amount / usdToRub;
                else if (fromCurrency == "RUB" && toCurrency == "EUR")
                    result = amount / eurToRub;
                else if (fromCurrency == "USD" && toCurrency == "EUR")
                    result = amount / eurToUsd;
                else if (fromCurrency == toCurrency)
                    result = amount;
                else
                {
                    Console.WriteLine("Ошибка: Неподдерживаемая конвертация!");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"Результат: {amount} {fromCurrency} = {result:F2} {toCurrency}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Неверный формат данных!");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static void DepositCalculator()
        {
            Console.Clear();
            Console.WriteLine("=== КАЛЬКУЛЯТОР ВКЛАДОВ ===");

            try
            {
                Console.Write("Сумма вклада (руб): ");
                double amount = double.Parse(Console.ReadLine());

                Console.Write("Срок вклада (месяцев): ");
                int months = int.Parse(Console.ReadLine());

                Console.Write("Процентная ставка (% годовых): ");
                double rate = double.Parse(Console.ReadLine());

                Console.Write("Тип вклада (1 - без капитализации, 2 - с капитализацией): ");
                string depositType = Console.ReadLine();

                if (amount <= 0 || months <= 0 || rate <= 0)
                {
                    Console.WriteLine("Ошибка: Все значения должны быть положительными!");
                    Console.ReadKey();
                    return;
                }

                double income = 0;
                double totalAmount = 0;

                if (depositType == "1")
                {
                    income = amount * rate * months / 12 / 100;
                    totalAmount = amount + income;
                }
                else if (depositType == "2")
                {
                    double monthlyRate = rate / 100 / 12;
                    totalAmount = amount * Math.Pow(1 + monthlyRate, months);
                    income = totalAmount - amount;
                }
                else
                {
                    Console.WriteLine("Ошибка: Неверный тип вклада!");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("\nРезультаты расчета:");
                Console.WriteLine($"Доход по вкладу: {income:F2} руб");
                Console.WriteLine($"Итоговая сумма: {totalAmount:F2} руб");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Неверный формат данных!");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}
