//***********************************************************************
//* Практическая работа № 13                                            *
//* Выполнила: Кондратюк Е.С., группа 2ИСП                              *
//* Задание: Высокоуровневые языки програмирования                      *
//***********************************************************************
using System;
namespace Pr.r._13
{
    internal class Program
    {
        static bool Palindrome(string line, int left, int right)
        {
            if (left >= right)
            {
                return true;
            }
            else
            {
                if (line[left] == ' ')
                {
                    left++;
                    return Palindrome(line, left, right);
                }
                if (line[right] == ' ')
                {
                    right--;
                    return Palindrome(line, left, right);
                }
                if (line[left] == line[right])
                {
                    left++;
                    right--;
                    return Palindrome(line, left, right);
                }
                else
                {
                    return false;
                }
            }
        }
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ошибка: " + ex.Message);
            Console.ForegroundColor = ConsoleColor.White;
            Console.ReadKey();
        }
        static string CheckString(string input)
        {
            if (String.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Вы ничего не ввели! Попробуйте еще раз.");
            }
            for (int i = 0; i < input.Length; i++)
            {
                if (!Char.IsLetter(input[i]) && input[i] != ' ')
                {
                    throw new FormatException("Строка должна содержать только буквы и пробелы!");
                }
            }
            return input;
        }
        static string PrintInfo()
        {
            Console.Title = "Практическая работа № 13";
            Console.BackgroundColor = ConsoleColor.DarkMagenta;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.WriteLine("Здравствуйте!");
            Console.Write("Пожалуйста, введите строку: ");
            string line = Console.ReadLine();
            return CheckString(line);
        }
        static bool AskToRepeat()
        {
            while (true)
            {
                Console.Write("Вы хотите повторить программу? (Да - 1, Нет - 0): ");
                string choice =Console.ReadLine();
                switch (choice)
                {
                    case "0":
                        {
                            return false;
                        }
                    case "1":
                        {
                            return true;
                        }
                    default:
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Нет такого варианта! Попробуйте снова.");
                            Console.ForegroundColor = ConsoleColor.White;
                            break;
                        }
                }
            }
        }
        static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    string line = PrintInfo();
                    string lowerline = line.ToLower();
                    int left = 0, right = lowerline.Length - 1;
                    bool result = Palindrome(lowerline, left, right);
                    if (result == true)
                    {
                        Console.WriteLine("Эта строка является палиндромом!");
                    }
                    else
                    {
                        Console.WriteLine("Эта строка не является палиндромом!");
                    }
                    if (AskToRepeat() == false)
                    {
                        return;
                    }
                }
                catch (ArgumentOutOfRangeException aoorex)
                {
                    HandleError(aoorex);
                }
                catch (FormatException fex)
                {
                    HandleError(fex);
                }
                catch (OverflowException oex)
                {
                    HandleError(oex);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
            }
        }
    }
}
