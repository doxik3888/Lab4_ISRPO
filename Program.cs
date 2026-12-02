using System;

namespace server
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Здравствуйте!");
            Console.WriteLine("Меня зовут Демочкин Дмитрий Александрович");
            Console.WriteLine("Учусь в ИСП-241");
            Console.WriteLine($"Текущая дата: 03.12.2026");
            
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 — Показать ФИО");
                Console.WriteLine("2 — Показать группу");
                Console.WriteLine("3 — Показать дату");
                Console.WriteLine("4 — Выход");
                
                Console.Write("Выберите пункт: ");
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("ФИО: Демочкин Дмитрий Александрович");
                        break;
                    case "2":
                        Console.WriteLine("Группа: ИСП-241");
                        break;
                    case "3":
                        Console.WriteLine($"Дата: 03.12.2026");
                        break;
                    case "4":
                        exit = true;
                        Console.WriteLine("Выход из программы");
                        break;
                    default:
                        Console.WriteLine("Неверный ввод");
                        break;
                }
            }
        }
    }
}