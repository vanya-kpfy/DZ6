using System;
using System.Collections.Generic;
using System.IO;

namespace DZ6.Classes
{
    //--------------------------------------------------------------------------------------------------//
    //                                     Абстрактный класс Boat                                       //
    //--------------------------------------------------------------------------------------------------//

    // АБСТРАКТНЫЙ КЛАСС - принцип абстракции
    // Определяет общий интерфейс для всех типов лодок
    public abstract class Boat
    {
        // СВОЙСТВА - принцип инкапсуляции
        // Свойства на чтение-запись (read-write)
        public string Model { get; set; }           // Модель лодки
        public int Year { get; set; }               // Год выпуска
        public decimal BasePrice { get; set; }      // Базовая цена аренды за час

        // Свойство только на чтение (read-only) с защищенным set
        // Это означает, что внешний код не может напрямую изменить доступность лодки
        public bool IsAvailable { get; protected set; }

        // КОНСТРУКТОР - вызывается при создании объекта
        // protected - доступен только классам-наследникам
        protected Boat(string model, int year, decimal basePrice)
        {
            // Инициализация полей объекта
            Model = model;
            Year = year;
            BasePrice = basePrice;
            IsAvailable = true; // При создании лодка всегда доступна
        }

        // АБСТРАКТНЫЕ МЕТОДЫ - принцип полиморфизма
        // Не имеют реализации в этом классе, должны быть реализованы в наследниках
        public abstract decimal CalculateRentalPrice(int hours); // Расчет стоимости аренды
        public abstract string GetBoatType();                    // Получение типа лодки

        // ВИРТУАЛЬНЫЕ МЕТОДЫ - могут быть переопределены в наследниках
        // Метод аренды лодки
        public virtual void Rent()
        {
            // Проверяем, доступна ли лодка для аренды
            if (IsAvailable)
            {
                IsAvailable = false; // Помечаем лодку как арендованную
                Console.WriteLine($"{Model} арендована");
            }
            else
            {
                Console.WriteLine($"{Model} уже арендована");
            }
        }

        // Метод возврата лодки
        public virtual void Return()
        {
            IsAvailable = true; // Помечаем лодку как доступную
            Console.WriteLine($"{Model} возвращена");
        }

        // ОБЩИЕ МЕТОДЫ - доступны всем наследникам без переопределения
        // Отображение информации о лодке
        public void DisplayInfo()
        {
            Console.WriteLine($"Модель: {Model}, Год: {Year}, Тип: {GetBoatType()}");
            Console.WriteLine($"Базовая цена: {BasePrice} руб/час, Доступна: {(IsAvailable ? "Да" : "Нет")}");
        }
    }
    //--------------------------------------------------------------------------------------------------//
    //                                Класс MotorBoat (моторная лодка)                                  //
    //--------------------------------------------------------------------------------------------------//

    // КЛАСС-НАСЛЕДНИК - принцип наследования
    // MotorBoat наследует все свойства и методы от Boat
    public class MotorBoat : Boat
    {
        // ДОПОЛНИТЕЛЬНЫЕ СВОЙСТВА - специфичные для моторных лодок
        public int EnginePower { get; set; }        // Мощность двигателя в лошадиных силах
        public int FuelCapacity { get; set; }       // Емкость топливного бака в литрах
        public bool HasCabin { get; set; }          // Наличие кабины (true/false)

        // ПЕРВЫЙ КОНСТРУКТОР - базовый конструктор
        // : base(...) - вызов конструктора родительского класса
        public MotorBoat(string model, int year, decimal basePrice, int enginePower)
                : base(model, year, basePrice) // Передаем параметры в конструктор Boat
        {
            // Инициализация специфичных свойств
            EnginePower = enginePower;
            FuelCapacity = 100; // значение по умолчанию
            HasCabin = false;   // значение по умолчанию
        }

        // ВТОРОЙ КОНСТРУКТОР - расширенный конструктор
        // Принцип перегрузки методов - два метода с одним именем, но разными параметрами
        public MotorBoat(string model, int year, decimal basePrice, int enginePower,
                        int fuelCapacity, bool hasCabin)
            : base(model, year, basePrice)
        {
            EnginePower = enginePower;
            FuelCapacity = fuelCapacity;
            HasCabin = hasCabin;
        }

        // РЕАЛИЗАЦИЯ АБСТРАКТНЫХ МЕТОДОВ - обязательная реализация
        // Расчет стоимости аренды для моторной лодки
        public override decimal CalculateRentalPrice(int hours)
        {
            // Базовая стоимость = цена за час × количество часов
            decimal price = BasePrice * hours;

            // НАДБАВКИ К СТОИМОСТИ:
            // Если мощность больше 50 л.с. - +20% к стоимости
            if (EnginePower > 50) price *= 1.2m;
            // Если есть кабина - +15% к стоимости
            if (HasCabin) price *= 1.15m;

            return price;
        }

        // Возвращает тип лодки
        public override string GetBoatType()
        {
            return "Моторная лодка";
        }

        // СПЕЦИФИЧНЫЕ МЕТОДЫ - только для моторных лодок
        public void StartEngine()
        {
            Console.WriteLine($"{Model}: Двигатель запущен ({EnginePower} л.с.)");
        }

        public void StopEngine()
        {
            Console.WriteLine($"{Model}: Двигатель остановлен");
        }

        public void CheckFuel()
        {
            Console.WriteLine($"{Model}: Топливный бак {FuelCapacity} литров");
        }

        // ПЕРЕОПРЕДЕЛЕНИЕ ВИРТУАЛЬНОГО МЕТОДА - принцип полиморфизма
        // Дополняем базовую логику аренды запуском двигателя
        public override void Rent()
        {
            base.Rent(); // Вызываем метод Rent из родительского класса
            if (!IsAvailable) // Если лодка успешно арендована
            {
                StartEngine(); // Запускаем двигатель
            }
        }
    }
    //--------------------------------------------------------------------------------------------------//
    //                                  Класс RowBoat (гребная лодка)                                   //
    //--------------------------------------------------------------------------------------------------//

    // ВТОРОЙ КЛАСС-НАСЛЕДНИК
    public class RowBoat : Boat
    {
        // Свойства, специфичные для гребных лодок
        public int SeatingCapacity { get; set; }    // Вместимость (количество человек)
        public string Material { get; set; }        // Материал корпуса
        public bool HasOars { get; set; }           // Наличие весел

        // ПЕРВЫЙ КОНСТРУКТОР
        public RowBoat(string model, int year, decimal basePrice, int seatingCapacity)
            : base(model, year, basePrice)
        {
            SeatingCapacity = seatingCapacity;
            Material = "Алюминий"; // значение по умолчанию
            HasOars = true;        // значение по умолчанию
        }

        // ВТОРОЙ КОНСТРУКТОР
        public RowBoat(string model, int year, decimal basePrice, int seatingCapacity,
                      string material, bool hasOars)
            : base(model, year, basePrice)
        {
            SeatingCapacity = seatingCapacity;
            Material = material;
            HasOars = hasOars;
        }

        // РЕАЛИЗАЦИЯ АБСТРАКТНЫХ МЕТОДОВ - своя логика расчета
        public override decimal CalculateRentalPrice(int hours)
        {
            decimal price = BasePrice * hours;

            // ЛОГИКА РАСЧЕТА ДЛЯ ГРЕБНЫХ ЛОДОК:
            // Если вместимость больше 4 человек - +10%
            if (SeatingCapacity > 4) price *= 1.1m;
            // Разные коэффициенты в зависимости от материала
            if (Material == "Пластик") price *= 0.9m;   // Пластик дешевле
            else if (Material == "Дерево") price *= 1.2m; // Дерево дороже

            return price;
        }
        public override string GetBoatType()
        {
            return "Гребная лодка";
        }

        // СПЕЦИФИЧНЫЕ МЕТОДЫ для гребных лодок
        public void Row()
        {
            if (HasOars)
            {
                Console.WriteLine($"{Model}: Гребем веслами!");
            }
            else
            {
                Console.WriteLine($"{Model}: Весла отсутствуют!");
            }
        }
        public void CheckCapacity()
        {
            Console.WriteLine($"{Model}: Вмещает {SeatingCapacity} человек");
        }
        public void DisplayMaterial()
        {
            Console.WriteLine($"{Model}: Материал корпуса - {Material}");
        }

        // ПЕРЕОПРЕДЕЛЕНИЕ МЕТОДА АРЕНДЫ
        public override void Rent()
        {
            base.Rent();
            if (!IsAvailable)
            {
                Row(); // При аренде гребной лодки "гребем"
            }
        }
    }

    //--------------------------------------------------------------------------------------------------//
    //                                       Класс RentalSystem                                         //
    //--------------------------------------------------------------------------------------------------//

    // КЛАСС ДЛЯ УПРАВЛЕНИЯ СИСТЕМОЙ АРЕНДЫ
    // Демонстрирует композицию - содержит коллекции других объектов
    public class RentalSystem
    {
        // ПРИВАТНЫЕ ПОЛЯ - принцип инкапсуляции
        private List<Boat> boats;           // Список всех лодок в системе
        private List<string> rentalHistory; // История аренд

        // ПУБЛИЧНЫЕ СВОЙСТВА
        public string CompanyName { get; set; }  // Название компании

        // Свойство только для чтения - вычисляемое значение
        public int TotalBoats => boats.Count; // Общее количество лодок

        // Свойство с вычисляемым значением
        public int AvailableBoats
        {
            get
            {
                // LINQ-запрос для поиска доступных лодок
                return boats.FindAll(b => b.IsAvailable).Count;
            }
        }

        // КОНСТРУКТОР
        public RentalSystem(string companyName)
        {
            CompanyName = companyName;
            boats = new List<Boat>();        // Инициализация пустого списка
            rentalHistory = new List<string>();
        }

        // МЕТОДЫ УПРАВЛЕНИЯ ЛОДКАМИ
        public void AddBoat(Boat boat)
        {
            boats.Add(boat);
            Console.WriteLine($"Лодка {boat.Model} добавлена в систему");
        }

        public void RemoveBoat(string model)
        {
            // Поиск лодки по модели
            Boat boat = boats.Find(b => b.Model == model);
            if (boat != null)
            {
                boats.Remove(boat);
                Console.WriteLine($"Лодка {model} удалена из системы");
            }
        }

        // МЕТОД АРЕНДЫ ЛОДКИ
        public void RentBoat(string model, int hours, string customerName)
        {
            // Поиск доступной лодки по модели
            Boat boat = boats.Find(b => b.Model == model && b.IsAvailable);
            if (boat != null)
            {
                // ПОЛИМОРФИЗМ: вызов метода CalculateRentalPrice
                // Реальная реализация зависит от типа лодки
                decimal price = boat.CalculateRentalPrice(hours);
                boat.Rent(); // Помечаем лодку как арендованную

                // Добавляем запись в историю
                string record = $"{DateTime.Now}: {customerName} арендовал(а) {model} на {hours} часов за {price} руб.";
                rentalHistory.Add(record);
                Console.WriteLine(record);
            }
            else
            {
                Console.WriteLine($"Лодка {model} недоступна для аренды");
            }
        }

        public void ReturnBoat(string model)
        {
            // Поиск арендованной лодки
            Boat boat = boats.Find(b => b.Model == model && !b.IsAvailable);
            if (boat != null)
            {
                boat.Return();
                Console.WriteLine($"Лодка {model} возвращена");
            }
        }

        // МЕТОДЫ ОТОБРАЖЕНИЯ ИНФОРМАЦИИ
        public void DisplayAllBoats()
        {
            Console.WriteLine($"\n=== Все лодки ({CompanyName}) ===");
            foreach (var boat in boats)
            {
                boat.DisplayInfo(); // ПОЛИМОРФИЗМ: вызов виртуального метода
                Console.WriteLine("---");
            }
        }

        public void DisplayAvailableBoats()
        {
            Console.WriteLine($"\n=== Доступные лодки ({AvailableBoats} из {TotalBoats}) ===");
            foreach (var boat in boats)
            {
                if (boat.IsAvailable)
                {
                    boat.DisplayInfo();
                    Console.WriteLine("---");
                }
            }
        }

        public void DisplayRentalHistory()
        {
            Console.WriteLine($"\n=== История аренды ===");
            foreach (var record in rentalHistory)
            {
                Console.WriteLine(record);
            }
        }

        // МЕТОД ЗАГРУЗКИ ДАННЫХ ИЗ ФАЙЛА
        public void LoadBoatsFromFile(string filename)
        {
            try
            {
                // Чтение всех строк из файла
                string[] lines = File.ReadAllLines(filename);
                foreach (string line in lines)
                {
                    // Разделение строки на части по запятым
                    string[] data = line.Split(',');
                    if (data.Length >= 4)
                    {
                        string type = data[0].Trim();
                        string model = data[1].Trim();
                        int year = int.Parse(data[2].Trim());
                        decimal price = decimal.Parse(data[3].Trim());

                        // СОЗДАНИЕ ОБЪЕКТОВ В ЗАВИСИМОСТИ ОТ ТИПА
                        if (type == "Motor")
                        {
                            int power = data.Length > 4 ? int.Parse(data[4].Trim()) : 30;
                            AddBoat(new MotorBoat(model, year, price, power));
                        }
                        else if (type == "Row")
                        {
                            int capacity = data.Length > 4 ? int.Parse(data[4].Trim()) : 3;
                            AddBoat(new RowBoat(model, year, price, capacity));
                        }
                    }
                }
                Console.WriteLine($"Данные загружены из файла {filename}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки файла: {ex.Message}");
            }
        }
    }

}
