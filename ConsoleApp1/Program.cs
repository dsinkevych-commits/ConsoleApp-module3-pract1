using System;

namespace GasStationCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Встановлюємо кодування для правильного відображення української мови
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("--- Розрахунок вартості бензину ---");

            // 1. Введення кількості літрів
            Console.Write("Введіть кількість літрів: ");
            if (!double.TryParse(Console.ReadLine(), out double liters) || liters <= 0)
            {
                Console.WriteLine("Помилка: введіть коректну кількість літрів.");
                return;
            }

            // 2. Вибір марки бензину (ціни вказані умовні)
            Console.Write("Введіть марку бензину (92, 95 або 98): ");
            string brand = Console.ReadLine();
            double pricePerLiter = 0;

            switch (brand)
            {
                case "92": pricePerLiter = 48.50; break;
                case "95": pricePerLiter = 52.00; break;
                case "98": pricePerLiter = 56.00; break;
                default:
                    Console.WriteLine("Помилка: невідома марка бензину.");
                    return;
            }

            // 3. Перевірка наявності дисконтної картки
            Console.Write("Чи є у вас дисконтна картка? (так/ні): ");
            string hasCardStr = Console.ReadLine().ToLower();
            bool hasDiscount = (hasCardStr == "так" || hasCardStr == "y");

            // 4. Розрахунок
            double totalCost = liters * pricePerLiter;
            if (hasDiscount)
            {
                double discountRate = 0.05; // Знижка 5%
                totalCost -= totalCost * discountRate;
                Console.WriteLine("Застосовано знижку 5%!");
            }

            // 5. Виведення результату
            Console.WriteLine($"\nДо сплати: {totalCost:F2} грн.");

            Console.ReadLine(); // Щоб консоль не закривалась одразу
        }
    }
}
