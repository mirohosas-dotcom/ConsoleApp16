
using System;

namespace ConsoleApp34
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("КАЛЬКУЛЯТОР СИСТЕМ ЧИСЛЕННЯ");
                Console.WriteLine("1. З десяткової у двійкову");
                Console.WriteLine("2. З двійкової у десяткову");
                Console.WriteLine("3. З десяткової у шістнадцяткову");
                Console.WriteLine("4. З шістнадцяткової у десяткову");

                Console.Write("Оберіть операцію: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                Console.Write("Введіть число: ");
                string number = Console.ReadLine();

                int result;

                switch (choice)
                {
                    case 1:
                        result = int.Parse(number);

                        if (result < 0)
                            throw new Exception("Число не може бути від'ємним.");

                        Console.WriteLine("Результат: " +
                            Convert.ToString(result, 2));
                        break;

                    case 2:
                        result = Convert.ToInt32(number, 2);

                        Console.WriteLine("Результат: " + result);
                        break;

                    case 3:
                        result = int.Parse(number);

                        if (result < 0)
                            throw new Exception("Число не може бути від'ємним.");

                        Console.WriteLine("Результат: " +
                            Convert.ToString(result, 16).ToUpper());
                        break;

                    case 4:
                        result = Convert.ToInt32(number, 16);

                        Console.WriteLine("Результат: " + result);
                        break;

                    default:
                        throw new Exception("Неправильний вибір операції.");
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Помилка: число виходить за межі типу int.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: неправильний формат введення.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }
    }
}
