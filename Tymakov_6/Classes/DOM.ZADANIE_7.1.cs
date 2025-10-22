using System;

namespace Tymakov_6.Classes
{
    internal class DOM
    {
        // Статическое поле для хранения последнего использованного номера здания
        private static int _lastBuildingNumber = 0;

        // Закрытые поля класса
        private int _buildingNumber;     // Уникальный номер здания
        private double _height;          // Высота здания в метрах
        private int _floors;             // Количество этажей
        private int _apartments;         // Количество квартир
        private int _entrances;          // Количество подъездов

        // Статический метод для генерации следующего уникального номера здания
        private static int GenerateNextBuildingNumber()
        {
            _lastBuildingNumber++;  // Увеличиваем значение статического поля
            return _lastBuildingNumber;
        }

        // Конструктор по умолчанию
        public DOM()
        {
            _buildingNumber = GenerateNextBuildingNumber();  // Генерируем уникальный номер
            _height = 0;
            _floors = 0;
            _apartments = 0;
            _entrances = 0;
        }

        // Конструктор с параметрами
        public DOM(double height, int floors, int apartments, int entrances)
        {
            _buildingNumber = GenerateNextBuildingNumber();  // Генерируем уникальный номер
            SetHeightFloorsApartmentsEntrances(height, floors, apartments, entrances);
        }

        //--------------------------------------------------------------------------------------------------//
        //                              Метод для заполнения данных (сеттер)                                //
        //--------------------------------------------------------------------------------------------------//

        // Установить высоту здания, количество этажей, количество квартир, количество подъездов
        public void SetHeightFloorsApartmentsEntrances(double height, int floors, int apartments, int entrances)
        {
            if (height < 0) throw new ArgumentException("Высота здания не может быть отрицательной");
            _height = height;
            if (floors <= 0) throw new ArgumentException("Количество этажей должно быть положительным числом");
            _floors = floors;
            if (apartments < 0) throw new ArgumentException("Количество квартир не может быть отрицательным");
            _apartments = apartments;
            if (entrances <= 0) throw new ArgumentException("Количество подъездов должно быть положительным числом");
            _entrances = entrances;
        }

        //--------------------------------------------------------------------------------------------------//
        //                                 Методы для чтения данных (геттеры)                               //
        //--------------------------------------------------------------------------------------------------//

        // Получить уникальный номер здания
        public int GetBuildingNumber()
        {
            return _buildingNumber;
        }

        // Получить высоту здания
        public double GetHeight()
        {
            return _height;
        }

        // Получить количество этажей
        public int GetFloors()
        {
            return _floors;
        }

        // Получить количество квартир
        public int GetApartments()
        {
            return _apartments;
        }

        // Получить количество подъездов
        public int GetEntrances()
        {
            return _entrances;
        }

        // Статический метод для получения последнего использованного номера здания
        public static int GetLastBuildingNumber()
        {
            return _lastBuildingNumber;
        }

        //--------------------------------------------------------------------------------------------------//
        //                          Методы вычисления дополнительных характеристик                          //
        //--------------------------------------------------------------------------------------------------//

        // Вычислить высоту одного этажа
        public double CalculateFloorHeight()
        {
            if (_floors == 0)
                return 0;
            return _height / _floors;  // Высота этажа = общая высота / количество этажей
        }

        // Вычислить количество квартир в одном подъезде
        public double CalculateApartmentsPerEntrance()
        {
            if (_entrances == 0)
                return 0;
            return (double)_apartments / _entrances;  // Квартир в подъезде = общее количество / подъезды
        }

        // Вычислить количество квартир на одном этаже
        public double CalculateApartmentsPerFloor()
        {
            if (_floors == 0)
                return 0;
            return (double)_apartments / _floors;  // Квартир на этаже = общее количество / этажи
        }

        // Вычислить количество квартир на этаже в подъезде
        public double CalculateApartmentsPerFloorInEntrance()
        {
            if (_floors == 0 || _entrances == 0)
                return 0;
            return (double)_apartments / (_floors * _entrances);  // Квартир на этаже в подъезде
        }

        // Вычислить среднюю площадь одной квартиры (условно, на основе этажности)
        public double CalculateAverageApartmentArea()
        {
            if (_apartments == 0)
                return 0;

            // Условная формула: чем выше этажность, тем меньше средняя площадь квартир
            double baseArea = 60.0;  // Базовая площадь
            double coefficient = Math.Max(1.0, 10.0 / _floors);  // Коэффициент зависимости от этажности
            return baseArea * coefficient;
        }

        //--------------------------------------------------------------------------------------------------//
        //                                    Методы для вывода информации                                  //
        //--------------------------------------------------------------------------------------------------//

        // Вывести полную информацию о здании
        public void PrintBuildingInfo()
        {
            Console.WriteLine("-------------------- ИНФОРМАЦИЯ О ЗДАНИИ --------------------");
            Console.WriteLine($"Уникальный номер: {_buildingNumber}");
            Console.WriteLine($"Высота: {_height:F2} м");
            Console.WriteLine($"Этажность: {_floors} этажей");
            Console.WriteLine($"Количество квартир: {_apartments}");
            Console.WriteLine($"Количество подъездов: {_entrances}");
            Console.WriteLine("-------------------------------------------------------------");
        }

        // Вывести расчетные характеристики
        public void PrintCalculatedInfo()
        {
            Console.WriteLine("-------------------- РАСЧЕТНЫЕ ХАРАКТЕРИСТИКИ --------------------");
            Console.WriteLine($"Высота одного этажа: {CalculateFloorHeight():F2} м");
            Console.WriteLine($"Квартир в одном подъезде: {CalculateApartmentsPerEntrance()}");
            Console.WriteLine($"Квартир на одном этаже: {CalculateApartmentsPerFloor():F1}");
            Console.WriteLine($"Квартир на этаже в подъезде: {CalculateApartmentsPerFloorInEntrance():F1}");
            Console.WriteLine($"Средняя площадь квартиры: {CalculateAverageApartmentArea():F1} м");
            Console.WriteLine("------------------------------------------------------------------");
        }
    }
}
