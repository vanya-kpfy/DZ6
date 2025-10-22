using System;
using Tymakov_6.ZADANIE_7._1;

namespace Tymakov_6.Classes
{
    public class AccountBankModifical
    {
        // Статическая переменная для генерации уникальных номеров счетов
        private static long _lastAccountNumber = 1000000000000000000;

        // Закрытые поля
        private string _accountNumber3;
        private decimal _balance3;
        private BankScore _accountType3;

        // Статический метод для генерации следующего номера счета
        private static long GenerateNextAccountNumber()
        {
            _lastAccountNumber++;
            return _lastAccountNumber;
        }

        // Конструкторы
        public AccountBankModifical()
        {
            _accountNumber3 = GenerateNextAccountNumber().ToString();
            _balance3 = 0;
            _accountType3 = BankScore.Текущий;
        }

        public AccountBankModifical(decimal balance, BankScore accountType)
        {
            _accountNumber3 = GenerateNextAccountNumber().ToString();
            _balance3 = balance;
            _accountType3 = accountType;
        }

        //--------------------------------------------------------------------------------------------------//
        //                         Метод для пополнения счета (положить на счет)                            //
        //--------------------------------------------------------------------------------------------------//

        public bool Deposit(decimal amount)
        {
            // Проверяем, что сумма пополнения положительная
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма пополнения должна быть положительной. Запрошенная сумма: {amount}");
                return false;
            }

            // Увеличиваем баланс на указанную сумму
            _balance3 += amount;
            Console.WriteLine($"Успешно пополнено: {amount}. Новый баланс: {_balance3}");
            return true;
        }

        //--------------------------------------------------------------------------------------------------//
        //                                     Метод для снятия со счета                                    //
        //--------------------------------------------------------------------------------------------------//

        public bool Withdraw(decimal amount)
        {
            // Проверяем, что сумма снятия положительная
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма снятия должна быть положительной. Запрошенная сумма: {amount}");
                return false;
            }

            // Проверяем, достаточно ли средств на счете
            if (amount > _balance3)
            {
                Console.WriteLine($"Ошибка: Недостаточно средств. Запрошено: {amount}, доступно: {_balance3}");
                return false;
            }

            // Уменьшаем баланс на указанную сумму
            _balance3 -= amount;
            Console.WriteLine($"Успешно снято: {amount}. Новый баланс: {_balance3}");
            return true;
        }
        //--------------------------------------------------------------------------------------------------//
        //                       Метод для пополнения и снятия счет с исключениями                          //
        //--------------------------------------------------------------------------------------------------//

        public void DepositWithException(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException($"Сумма пополнения должна быть положительной. Запрошенная сумма: {amount}");

            _balance3 += amount;
            Console.WriteLine($"Успешно пополнено: {amount}. Новый баланс: {_balance3}");
        }
        public void WithdrawWithException(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException($"Сумма снятия должна быть положительной. Запрошенная сумма: {amount}");

            if (amount > _balance3)
                throw new InvalidOperationException($"Недостаточно средств. Запрошено: {amount}, доступно: {_balance3}");

            _balance3 -= amount;
            Console.WriteLine($"Успешно снято: {amount}. Новый баланс: {_balance3}");
        }
        //--------------------------------------------------------------------------------------------------//
        //                                 Методы для чтения данных (геттеры)                               //
        //--------------------------------------------------------------------------------------------------//

        // Получить номер счета (теперь только для чтения)
        public string GetAccountNumber()
        {
            return _accountNumber3;
        }
        // Получить баланс
        public decimal GetBalance()
        {
            return _balance3;
        }
        // Получить тип счета
        public BankScore GetAccountType()
        {
            return _accountType3;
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
            Console.WriteLine($"\t\tНомер счета: {_accountNumber3}");      // Выводим номер
            Console.WriteLine($"\t\tБаланс: {_balance3}");              // Выводим баланс в формате валюты
            Console.WriteLine($"\t\tТип счета: {_accountType3}");         // Выводим тип счета
            Console.WriteLine("-----------------------------------------------------------------------");
        }
    }
}
