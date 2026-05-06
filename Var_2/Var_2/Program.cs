using System;
using System.Collections;
using System.Linq;

namespace Var_2
{
    internal class Program
    {
        static ArrayList list = new ArrayList();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("РАБОТА С КОМПЛЕКСНЫМИ ЧИСЛАМИ");
                Console.WriteLine("1. Сложение");
                Console.WriteLine("2. Вычитание");
                Console.WriteLine("3. Умножение");
                Console.WriteLine("4. Показать все числа (LINQ)");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                string choice = Console.ReadLine();

                if (choice == "1") AddNumbers();
                else if (choice == "2") SubtractNumbers();
                else if (choice == "3") MultiplyNumbers();
                else if (choice == "4") ShowAllNumbers();
                else if (choice == "0") break;
                else Console.WriteLine("Ошибка!");

                Console.WriteLine("\nНажмите любую клавишу...");
                Console.ReadKey();
            }
        }

        static ComplexNumber InputNumber(string msg)
        {
            Console.WriteLine(msg);
            Console.Write("Действительная часть: ");
            double r = double.Parse(Console.ReadLine());
            Console.Write("Мнимая часть: ");
            double i = double.Parse(Console.ReadLine());
            return new ComplexNumber(r, i);
        }

        static void AddNumbers()
        {
            Console.WriteLine("\nСЛОЖЕНИЕ");
            ComplexNumber a = InputNumber("Первое число:");
            ComplexNumber b = InputNumber("Второе число:");
            ComplexNumber c = a.Add(b);

            list.Add(a);
            list.Add(b);
            list.Add(c);

            Console.WriteLine("\nРезультат: " + a + " + " + b + " = " + c);
        }

        static void SubtractNumbers()
        {
            Console.WriteLine("\nВЫЧИТАНИЕ");
            ComplexNumber a = InputNumber("Первое число:");
            ComplexNumber b = InputNumber("Второе число:");
            ComplexNumber c = a.Subtract(b);

            list.Add(a);
            list.Add(b);
            list.Add(c);

            Console.WriteLine("\nРезультат: " + a + " - " + b + " = " + c);
        }

        static void MultiplyNumbers()
        {
            Console.WriteLine("\nУМНОЖЕНИЕ");
            ComplexNumber a = InputNumber("Первое число:");
            ComplexNumber b = InputNumber("Второе число:");
            ComplexNumber c = a.Multiply(b);

            list.Add(a);
            list.Add(b);
            list.Add(c);

            Console.WriteLine("\nРезультат: " + a + " * " + b + " = " + c);
        }

        static void ShowAllNumbers()
        {
            Console.WriteLine("\n=== ВСЕ КОМПЛЕКСНЫЕ ЧИСЛА (LINQ) ===");

            if (list.Count == 0)
            {
                Console.WriteLine("Список пуст!");
                return;
            }

            var numbers = list.Cast<ComplexNumber>();
            Console.WriteLine($"\nВсего чисел: {numbers.Count()}");

            Console.WriteLine("\nСписок чисел:");
            int index = 1;
            foreach (var num in numbers)
            {
                Console.WriteLine($"{index++}. {num}");
            }

            var sum = numbers.Aggregate((x, y) => x.Add(y));
            Console.WriteLine($"\nСумма всех чисел: {sum}");

            double avgReal = numbers.Average(x => x.Real);
            Console.WriteLine($"Средняя действительная часть: {avgReal:F2}");

            double avgImag = numbers.Average(x => x.Imaginary);
            Console.WriteLine($"Средняя мнимая часть: {avgImag:F2}");

            double maxReal = numbers.Max(x => x.Real);
            Console.WriteLine($"Максимальная действительная часть: {maxReal}");

            double minReal = numbers.Min(x => x.Real);
            Console.WriteLine($"Минимальная действительная часть: {minReal}");

            var groups = numbers.GroupBy(x => x.Imaginary > 0 ? "Положительная" : x.Imaginary < 0 ? "Отрицательная" : "Нулевая");

            Console.WriteLine("\nГруппировка по знаку мнимой части:");
            foreach (var group in groups)
            {
                Console.WriteLine($"  {group.Key}: {group.Count()} чисел");
            }
        }
    }
}