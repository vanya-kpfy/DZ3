using System;
using DZ3.ZADANIE_3;

namespace DZ3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ZADANIE 1 
            Console.WriteLine("Задание 1 ================================================================");
            Console.WriteLine("Определить является ли последовательность из 10 чисел упорядочной по возврастанию:" + "\n");

            int[] numbers = new int[10];

            Console.WriteLine("Введите 10 чисел:");
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Число {i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            // Проверка с использованием break
            for (int i = 0; i < 9; i++)
            {
                if (numbers[i] >= numbers[i + 1])
                {
                    Console.WriteLine($"Нарушение на числе {numbers[i + 1]} (порядковый номер {i + 2})");
                    // Порядковый номер = индекс + 1 (так как пользователь считает с 1, а не с 0)
                    break; // break останавливает цикл при первом же нарушении порядка
                }

                // Если дошли до конца - последовательность упорядочена
                if (i == 8)
                {
                    Console.WriteLine("Последовательность упорядочена по возрастанию" + "\n");
                }
            }

            //ZADANIE 2
            Console.WriteLine("Задание 2 ================================================================");
            Console.WriteLine("По заданному номеру карты k (6 <= k <= 14) определить достоинство соответствующей карты:" + "\n");

            try
            {
                Console.Write("Введите номер карты (6-14): ");
                int k = int.Parse(Console.ReadLine());

                if (k < 6 || k > 14)
                    throw new Exception("Число должно быть от 6 до 14");

                string[] cards = { "шестерка", "семерка", "восьмерка", "девятка", "десятка", "валет", "дама", "король", "туз" };
                Console.WriteLine($"Это {cards[k - 6]}");
            }
            catch (FormatException) // Проверка формата ввода
            {
                Console.WriteLine("Ошибка: введите число");
            }
            catch (Exception ex) // Все ошибки возникающие во время выполнения приложения
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            finally // Конец
            {
                Console.WriteLine("Программа завершена." + "\n");
            }

            //ZADANIE 3
            Console.WriteLine("Задание 3 ================================================================");
            Console.WriteLine("Вывести в соответствии с входными данными таблицы определенные напитки: ");

            // Исходная таблица
            Console.WriteLine("==================================================");
            Console.WriteLine("|       Input          |         Output          |");
            Console.WriteLine("==================================================");
            Console.WriteLine("| Jabroni              | Patron Tequila          |");
            Console.WriteLine("| School Counselor     | Anything with Alcohol   |");
            Console.WriteLine("| Programmer           | Hipster Craft Beer      |");
            Console.WriteLine("| Bike Gang Member     | Moonshine               |");
            Console.WriteLine("| Politician           | Your tax dollars        |");
            Console.WriteLine("| Rapper               | Cristal                 |");
            Console.WriteLine("| anything else        | Beer                    |");
            Console.WriteLine("==================================================" + "\n");

            // Структура с DrinkRule в папке ZADANIE 3
            // Массив структур с профессиями и напитками
            DrinkRule[] rules = {
            new DrinkRule { Profession = "jabroni", Drink = "Patron Tequila" },
            new DrinkRule { Profession = "school counselor", Drink = "Anything with Alcohol" },
            new DrinkRule { Profession = "programmer", Drink = "Hipster Craft Beer" },
            new DrinkRule { Profession = "bike gang member", Drink = "Moonshine" },
            new DrinkRule { Profession = "politician", Drink = "Your tax dollars" },
            new DrinkRule { Profession = "rapper", Drink = "Cristal" }
            };

            Console.Write("Введите профессию: ");
            string input = Console.ReadLine();

            // Приводим к нижнему регистру и удаляем пробелы
            string normalizedInput = input?.ToLower().Trim() ?? ""; // Регистронезависимость - ToLower() обрабатывает любой регистр

            string drink = "Beer";

            // Ищем точное совпадение
            foreach (var rule in rules)
            {
                if (rule.Profession == normalizedInput)
                {
                    drink = rule.Drink;
                    break;
                }
            }
            Console.WriteLine("ОТВЕТ -> " + drink + "\n");

            //ZADANIE 4
            Console.WriteLine("Задание 4 ================================================================");
            Console.WriteLine("B зависимости от порядкового номера дня недели вывести его название: " + "\n");

            // В папке ZADANIE 4 есть enum со днями недели 
            try
            {
                Console.Write("Введите номер дня недели (1-7): ");
                int dayNumber = int.Parse(Console.ReadLine());

                // Проверка диапазона
                if (dayNumber < 1 || dayNumber > 7)
                {
                    Console.WriteLine("Ошибка: число должно быть от 1 до 7");
                    return;
                }

                // Преобразование числа в enum
                DayOfWeek day = (DayOfWeek)dayNumber;

                Console.WriteLine($"День недели: {day}" + "\n");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введено не число");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            //ZADANIE 5
            Console.WriteLine("Задание 5 ================================================================");
            Console.WriteLine("При встрече элемента Hello Kitty или Barbie doll необходимо положить их в “сумку”, т.е.прибавить к результату: " + "\n");

            // Создаем массив строк
            string[] toys = {
            "Car",
            "Hello Kitty",
            "Ball",
            "Barbie doll",
            "Teddy bear",
            "Hello Kitty",
            "Lego",
            "Barbie doll",
            "Doll"
            };

            int dollCount = 0; // Счетчик кукол в сумке

            // Обходим массив с помощью foreach
            foreach (string toy in toys)
            {
                // Проверяем, является ли игрушка куклой
                if (toy == "Hello Kitty" || toy == "Barbie doll")
                {
                    dollCount++; // Кладем куклу в сумку
                    Console.WriteLine($"Положили в сумку: {toy}");
                }
            }
            Console.WriteLine($"\nВсего кукол в сумке: {dollCount}");
        }
    }
}
