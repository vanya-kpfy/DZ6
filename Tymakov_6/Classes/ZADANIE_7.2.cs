using System;
using Tymakov_6.ZADANIE_7._1;

namespace Tymakov_6.Classes
{
    public class BankAccount
    {
        // Статическая переменная для генерации уникальных номеров счетов
        private static long _lastAccountNumber = 1000000000000000000; // Начальный номер счета (19 цифр)

        // Закрытые поля
        private string _accountNumber2;     // Номер счета будет генерироваться автоматически
        private decimal _balance2;          // Баланс
        private BankScore _accountType2;  // Тип счета

        // Статический метод для увеличения значения статической переменной
        private static long GenerateNextAccountNumber()
        {
            _lastAccountNumber++;  // Увеличиваем номер счета на 1
            return _lastAccountNumber;
        }

        // Конструктор по умолчанию - генерирует номер счета автоматически
        public BankAccount()
        {
            _accountNumber2 = GenerateNextAccountNumber().ToString();  // Генерируем уникальный номер
            _balance2 = 0;                                            // Начальный баланс = 0
            _accountType2 = BankScore.Текущий;                      // Тип по умолчанию
        }

        // Конструктор с параметрами (без номера счета)
        public BankAccount(decimal balance, BankScore accountType)
        {
            _accountNumber2 = GenerateNextAccountNumber().ToString();  // Генерируем уникальный номер
            _balance2 = balance;
            _accountType2 = accountType;
        }

        // Конструктор с полным набором параметров (если нужен специфичный номер)
        public BankAccount(string accountNumber, decimal balance, BankScore accountType)
        {
            // Проверяем валидность номера счета
            if (string.IsNullOrEmpty(accountNumber)) throw new ArgumentException("Номер счета не может быть пустым");

            if (accountNumber.Length != 19 && accountNumber.Length != 20) throw new ArgumentException("Номер счета должен содержать 19 или 20 цифр");

            foreach (char c in accountNumber)
            {
                if (!char.IsDigit(c)) throw new ArgumentException("Номер счета должен содержать только цифры");
            }
            _accountNumber2 = accountNumber;
            _balance2 = balance;
            _accountType2 = accountType;
        }

        //--------------------------------------------------------------------------------------------------//
        //                              Метод для заполнения данных (сеттер)                                //
        //--------------------------------------------------------------------------------------------------//

        // Установить баланс и тип счета
        public void SetAccountNumberBalanceTypeScore2(decimal balance, BankScore accountType)
        {
            // Баланс не может быть отрицательным
            if (balance < 0) throw new ArgumentException("Баланс не может быть отрицательным");
            _balance2 = balance;

            // Присваиваем значение типу счета
            _accountType2 = accountType;
        }

        //--------------------------------------------------------------------------------------------------//
        //                                   Методы для операций со счетом                                  //
        //--------------------------------------------------------------------------------------------------//

        // Пополнить счет
        public void Deposit(decimal value)
        {
            // Проверка: сумма пополнения должна быть положительной
            if (value <= 0) throw new ArgumentException("Сумма пополнения должна быть положительной");
            _balance2 += value;  // Увеличиваем баланс на указанную сумму
        }

        // Снять средства со счета
        public void Withdraw(decimal value)
        {
            // Проверка: сумма снятия должна быть положительной
            if (value <= 0) throw new ArgumentException("Сумма снятия должна быть положительной");

            // Проверка: достаточно ли средств на счете
            if (value > _balance2) throw new InvalidOperationException("Недостаточно средств на счете");
            _balance2 -= value;  // Уменьшаем баланс на указанную сумму
        }

        //--------------------------------------------------------------------------------------------------//
        //                                 Методы для чтения данных (геттеры)                               //
        //--------------------------------------------------------------------------------------------------//

        // Получить номер счета (теперь только для чтения)
        public string GetAccountNumber()
        {
            return _accountNumber2;
        }
        // Получить баланс
        public decimal GetBalance()
        {
            return _balance2;
        }
        // Получить тип счета
        public BankScore GetAccountType()
        {
            return _accountType2;
        }
        // Статический метод для получения последнего использованного номера счета
        public static long GetLastAccountNumber()
        {
            return _lastAccountNumber;
        }

        //--------------------------------------------------------------------------------------------------//
        //                                    Метод для вывода информации                                   //
        //--------------------------------------------------------------------------------------------------//

        // Вывести информацию о счете в красивом формате
        public void PrintAccountInfo()
        {
            Console.WriteLine("-------------------- Информация о банковском счете --------------------");
            Console.WriteLine($"\t\tНомер счета: {_accountNumber2}");      // Выводим номер
            Console.WriteLine($"\t\tБаланс: {_balance2}");              // Выводим баланс в формате валюты
            Console.WriteLine($"\t\tТип счета: {_accountType2}");         // Выводим тип счета
            Console.WriteLine("-----------------------------------------------------------------------");
        }
    }
}
