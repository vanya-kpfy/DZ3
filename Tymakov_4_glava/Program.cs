using System;

namespace Tymakov_4_glava
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //UPRAGHNENIE 4.1
            Console.WriteLine("Упражнение 4.1 ================================================================");
            Console.WriteLine("Число от 1 до 365 перевести в месяц и день месяца:" + "\n");

            Console.Write("Введите номер дня в году (1-365): ");
            int day = int.Parse(Console.ReadLine());

            // Массив с количеством дней в месяцах (невисокосный год)
            int[] daysInMonths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            // Массив с названиями месяцев
            string[] monthNames = { "января", "февраля", "марта", "апреля", "мая", "июня",
                               "июля", "августа", "сентября", "октября", "ноября", "декабря" };

            int currentDay = day;
            int month = 0;

            // Находим месяц и день
            for (int i = 0; i < daysInMonths.Length; i++) 
            {
                if (currentDay <= daysInMonths[i])
                {
                    month = i;
                    break; 
                }
                currentDay -= daysInMonths[i];
            }
            Console.WriteLine($"День {day} соответствует {currentDay} {monthNames[month]}" + "\n");

            //UPRAGHNENIE 4.2
            Console.WriteLine("Упражнение 4.2 ================================================================");
            Console.WriteLine("Добавить к предыдущему упражнению проверку числа (выработать исключение):" + "\n");

            try
            {
                Console.Write("Введите номер дня в году (1-365): ");
                string input = Console.ReadLine();

                // Проверка на пустой ввод
                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ArgumentException("Ошибка: введена пустая строка"); // Ключевое слово для создания и выброса исключений
                }

                int dayNumber = int.Parse(input);

                // Проверка диапазона с выбросом исключения
                if (dayNumber < 1 || dayNumber > 365) // Логическое ИЛИ
                {
                    Console.WriteLine("Ошибка: число должно быть от 1 до 365");
                    return;
                }

                // Массив с количеством дней в месяцах (невисокосный год)
                int[] dayInMonths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

                // Массив с названиями месяцев
                string[] monthsName = { "января", "февраля", "марта", "апреля", "мая", "июня",
                                   "июля", "августа", "сентября", "октября", "ноября", "декабря" };

                int currDay = dayNumber;
                int mon = 0;

                // Находим месяц и день
                for (int i = 0; i < dayInMonths.Length; i++)
                {
                    if (currDay <= dayInMonths[i])
                    {
                        mon = i;
                        break; 
                    }
                    currDay -= dayInMonths[i];
                }
                Console.WriteLine($"День {dayNumber} соответствует {currDay} {monthsName[month]}");
            }
            catch (ArgumentException ex) // Исключение сбрасывается, если один из передаваемых методу аргументов является недопустимым
            {
                Console.WriteLine(ex.Message);
            }
            catch (FormatException) // Формат ввода (число ли вообще)
            {
                Console.WriteLine("Ошибка: введено не число");
            }
            catch (OverflowException) // Перебор значения
            {
                Console.WriteLine("Ошибка: введено слишком большое число");
            }
            catch (Exception ex) // Все ошибки возникающие во время выполнения приложения
            {
                Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
            }
            finally // Конец программы
            {
                Console.WriteLine("Программа завершена." + "\n");
            }

            //DOMASHNEE ZADANIE 4.1
            Console.WriteLine("Домашнее задание 4.1 ==========================================================");
            Console.WriteLine("Изменить код, добавив в него учитывание високосного и невисокосного года:" + "\n");

            try
            {
                // Ввод года
                Console.Write("Введите год: ");
                int year = int.Parse(Console.ReadLine());

                // Проверка високосного года
                bool isLeapYear = (year % 4 == 0) && (year % 100 != 0 || year % 400 == 0); 
                int daysInYear = isLeapYear ? 366 : 365; // Условие ? значение_если_истина : значение_если_ложь (тернарный оператор)

                Console.WriteLine($"Год {year} - {(isLeapYear ? "високосный" : "не високосный")}");

                // Ввод дня
                Console.Write($"Введите день года (1-{daysInYear}): ");
                int dayNumber = int.Parse(Console.ReadLine());

                // Проверка диапазона
                if (dayNumber < 1 || dayNumber > daysInYear)
                {
                    Console.WriteLine($"Ошибка: день должен быть от 1 до {daysInYear}");
                    return; // Ключевое слово, которое используется для возврата значения из метода и немедленного завершения выполнения метода.
                }

                // Конвертация дня в дату
                int[] daysMonths = { 31, isLeapYear ? 29 : 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                string[] monthNam = { "января", "февраля", "марта", "апреля", "мая", "июня",
                                   "июля", "августа", "сентября", "октября", "ноября", "декабря" };

                int days = dayNumber;
                int mecyaz = 0;

                for (int i = 0; i < daysMonths.Length; i++)
                {
                    if (days <= daysMonths[i])
                    {
                        mecyaz = i;
                        break;
                    }
                    days -= daysMonths[i];
                }

                Console.WriteLine($"День {dayNumber} = {days} {monthNam[mecyaz]}");
            }
            catch (ArgumentException ex) // Исключение сбрасывается, если один из передаваемых методу аргументов является недопустимым
            {
                Console.WriteLine(ex.Message);
            }
            catch (FormatException) // Формат ввода (число ли вообще)
            {
                Console.WriteLine("Ошибка: введено не число");
            }
            catch (OverflowException) // Перебор значения
            {
                Console.WriteLine("Ошибка: введено слишком большое число");
            }
            catch (Exception ex) // Все ошибки возникающие во время выполнения приложения
            {
                Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
            }
            finally // Конец программы
            {
                Console.WriteLine("Программа завершена." + "\n");
            }
        }
    }
}

