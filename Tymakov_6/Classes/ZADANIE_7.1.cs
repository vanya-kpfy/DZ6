using System;
using Tymakov_6.ZADANIE_7._1;

namespace Tymakov_6.Classes
{
    public class AccounBank
    {
        // Закрытые поля (инкапсуляция данных)
        private string _accountNumber;     // Номер счета - строка т.к. может содержать буквы
        private decimal _balance;          // Баланс - decimal для точных финансовых расчетов
        private BankScore _accountType;  // Тип счета - используем созданный enum

        // Конструктор по умолчанию - создает объект без инициализации полей
        public AccounBank()
        {
        }

        // Конструктор с параметрами - создает объект и сразу заполняет поля
        public AccounBank(string accountNumber, decimal balance, BankScore accountType)
        {
            _accountNumber = accountNumber;  // Присваиваем переданный номер счета
            _balance = balance;              // Присваиваем переданный баланс
            _accountType = accountType;      // Присваиваем переданный тип счета
        }

        //--------------------------------------------------------------------------------------------------//
        //                              Метод для заполнения данных (сеттер)                                //
        //--------------------------------------------------------------------------------------------------//

        // Установить номер счета, баланс, тип счета
        public void SetAccountNumberBalanceTypeScore(string accountNumber, decimal balance, BankScore accountType)
        {
            // Проверка валидности входных данных
            if (string.IsNullOrEmpty(accountNumber)) throw new ArgumentException("Номер счета не может быть пустым");
            _accountNumber = accountNumber;

            // Баланс не может быть отрицательным
            if (balance < 0) throw new ArgumentException("Баланс не может быть отрицательным");
            _balance = balance;

            // Присваиваем значение типу счета
            _accountType = accountType;  
        }

        //--------------------------------------------------------------------------------------------------//
        //                                   Методы для операций со счетом                                  //
        //--------------------------------------------------------------------------------------------------//

        // Пополнить счет
        public void Deposit(decimal value)
        {
            // Проверка: сумма пополнения должна быть положительной
            if (value <= 0) throw new ArgumentException("Сумма пополнения должна быть положительной");
            _balance += value;  // Увеличиваем баланс на указанную сумму
        }

        // Снять средства со счета
        public void Withdraw(decimal value)
        {
            // Проверка: сумма снятия должна быть положительной
            if (value <= 0) throw new ArgumentException("Сумма снятия должна быть положительной");

            // Проверка: достаточно ли средств на счете
            if (value > _balance) throw new InvalidOperationException("Недостаточно средств на счете");
            _balance -= value;  // Уменьшаем баланс на указанную сумму
        }

        //--------------------------------------------------------------------------------------------------//
        //                                 Методы для чтения данных (геттеры)                               //
        //--------------------------------------------------------------------------------------------------//

        // Получить номер счета
        public string GetAccountNumber()
        {
            return _accountNumber;  
        }
        // Получить баланс
        public decimal GetBalance()
        {
            return _balance;  
        }
        // Получить тип счета
        public BankScore GetAccountType()
        {
            return _accountType; 
        }

        //--------------------------------------------------------------------------------------------------//
        //                                    Метод для вывода информации                               m   //
        //--------------------------------------------------------------------------------------------------//

        // Вывести информацию о счете в красивом формате
        public void PrintAccountInfo()
        {
            Console.WriteLine("-------------------- Информация о банковском счете --------------------");
            Console.WriteLine($"\t\tНомер счета: {_accountNumber}");      // Выводим номер
            Console.WriteLine($"\t\tБаланс: {_balance}");              // Выводим баланс в формате валюты
            Console.WriteLine($"\t\tТип счета: {_accountType}");         // Выводим тип счета
            Console.WriteLine("-----------------------------------------------------------------------");
        }
    }
}
