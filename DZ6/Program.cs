using DZ6.Classes;
using System;
using System.Collections.Generic;

namespace DZ6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА АРЕНДЫ ЛОДОК ===");

            // СОЗДАНИЕ ОБЪЕКТА СИСТЕМЫ АРЕНДЫ
            RentalSystem rentalSystem = new RentalSystem("Волжские просторы");

            // ЗАГРУЗКА ДАННЫХ ИЗ ФАЙЛА
            Console.WriteLine("\nПопытка загрузки данных из файла...");
            rentalSystem.LoadBoatsFromFile("boats.txt");

            // РЕЗЕРВНОЕ СОЗДАНИЕ ЛОДОК ЕСЛИ ФАЙЛ НЕ ЗАГРУЗИЛСЯ
            if (rentalSystem.TotalBoats == 0)
            {
                Console.WriteLine("\nФайл не найден или пуст. Создаем лодки вручную:");

                // СОЗДАНИЕ ОБЪЕКТОВ РАЗНЫХ ТИПОВ - принцип наследования
                // MotorBoat и RowBoat могут храниться в переменных типа Boat
                MotorBoat motorBoat1 = new MotorBoat("Yamaha 255", 2022, 1500, 60);
                MotorBoat motorBoat2 = new MotorBoat("Bayliner 245", 2023, 2000, 80, 150, true);

                RowBoat rowBoat1 = new RowBoat("Нептун-3", 2020, 500, 3);
                RowBoat rowBoat2 = new RowBoat("Волна-5", 2021, 700, 5, "Пластик", true);

                // ДОБАВЛЕНИЕ В СИСТЕМУ
                rentalSystem.AddBoat(motorBoat1);
                rentalSystem.AddBoat(motorBoat2);
                rentalSystem.AddBoat(rowBoat1);
                rentalSystem.AddBoat(rowBoat2);
            }

            // ДЕМОНСТРАЦИЯ РАБОТЫ СИСТЕМЫ
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("ДЕМОНСТРАЦИЯ ПРИНЦИПОВ ООП В РАБОТЕ");
            Console.WriteLine(new string('=', 50));

            // 1. ДЕМОНСТРАЦИЯ ИНКАПСУЛЯЦИИ - работа через методы
            Console.WriteLine("\n1. ИНКАПСУЛЯЦИЯ - отображение информации через методы:");
            rentalSystem.DisplayAllBoats();

            // 2. ДЕМОНСТРАЦИЯ ПОЛИМОРФИЗМА
            Console.WriteLine("\n2. ПОЛИМОРФИЗМ - разные типы лодок обрабатываются одинаково:");
            Console.WriteLine("--- Процесс аренды ---");
            rentalSystem.RentBoat("Yamaha 255", 3, "Иван Петров");
            rentalSystem.RentBoat("Нептун-3", 2, "Мария Сидорова");

            // Показываем изменения после аренды
            rentalSystem.DisplayAvailableBoats();

            // 3. ДЕМОНСТРАЦИЯ НАСЛЕДОВАНИЯ
            Console.WriteLine("\n3. НАСЛЕДОВАНИЕ - специфичные методы каждого типа:");
            Console.WriteLine("--- Специфичные методы лодок ---");

            // В реальной системе здесь был бы код для доступа к конкретным лодкам
            // Для демонстрации создадим временные объекты
            MotorBoat tempMotor = new MotorBoat("Demo Motor", 2023, 1000, 50);
            RowBoat tempRow = new RowBoat("Demo Row", 2023, 500, 4);

            tempMotor.StartEngine();
            tempMotor.CheckFuel();
            tempRow.Row();
            tempRow.CheckCapacity();

            // 4. ДЕМОНСТРАЦИЯ АБСТРАКЦИИ
            Console.WriteLine("\n4. АБСТРАКЦИЯ - работа с лодками через общий интерфейс:");
            Console.WriteLine("--- Расчет стоимости через абстрактный метод ---");

            // Создаем список для демонстрации
            List<Boat> demoBoats = new List<Boat>
        {
            new MotorBoat("Моторная-Демо", 2023, 1200, 45),
            new RowBoat("Гребная-Демо", 2023, 600, 4)
        };

            // ОДИНАКОВЫЙ КОД ДЛЯ РАЗНЫХ ТИПОВ ЛОДОК - принцип полиморфизма
            foreach (var boat in demoBoats)
            {
                decimal price3h = boat.CalculateRentalPrice(3);
                decimal price8h = boat.CalculateRentalPrice(8);
                Console.WriteLine($"{boat.GetBoatType()} {boat.Model}:");
                Console.WriteLine($"  3 часа - {price3h} руб.");
                Console.WriteLine($"  8 часов - {price8h} руб.");
            }

            // ИСТОРИЯ АРЕНДЫ
            rentalSystem.DisplayRentalHistory();

            // ИНТЕРАКТИВНАЯ ЧАСТЬ - работа с пользователем
            Console.WriteLine("\n" + new string('=', 30));
            Console.WriteLine("ИНТЕРАКТИВНЫЙ РЕЖИМ");
            Console.WriteLine(new string('=', 30));
            InteractiveRental(rentalSystem);

            Console.WriteLine("\nПрограмма завершена. Нажмите любую клавишу...");
            Console.ReadKey();
        }

        // МЕТОД ДЛЯ ИНТЕРАКТИВНОЙ АРЕНДЫ
        static void InteractiveRental(RentalSystem rentalSystem)
        {
            Console.WriteLine("\nХотите арендовать лодку? (да/нет)");
            string answer = Console.ReadLine();

            if (answer?.ToLower() == "да")
            {
                Console.WriteLine("\nДоступные лодки:");
                rentalSystem.DisplayAvailableBoats();

                // ВВОД ДАННЫХ ОТ ПОЛЬЗОВАТЕЛЯ
                Console.Write("Введите модель лодки: ");
                string model = Console.ReadLine();

                Console.Write("Введите количество часов: ");
                int hours = int.Parse(Console.ReadLine());

                Console.Write("Введите ваше имя: ");
                string name = Console.ReadLine();

                // ВЫПОЛНЕНИЕ АРЕНДЫ
                rentalSystem.RentBoat(model, hours, name);

                Console.WriteLine("\nСпасибо за использование нашей системы аренды!");
            }
            else
            {
                Console.WriteLine("До свидания!");
            }
        }
    }
}
