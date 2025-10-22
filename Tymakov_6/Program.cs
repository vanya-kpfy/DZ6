using System;
using Tymakov_6.ZADANIE_7._1;
using Tymakov_6.Classes;

namespace Tymakov_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //--------------------------------------------------------------------------------------------------//
            //                                         УПРАЖНЕНИЕ 7.1                                           //
            //--------------------------------------------------------------------------------------------------//

            // Создаем объект класса AccounBank
            AccounBank account = new AccounBank();

            // Заполняем поля счета через методы
            account.SetAccountNumberBalanceTypeScore("40817810099910004567", 125000.85m, BankScore.Текущий);  // Устанавливаем номер счета

            // Выводим информацию об объекте класса на печать
            account.PrintAccountInfo();

            //--------------------------------------------------------------------------------------------------//
            //                                         УПРАЖНЕНИЕ 7.2                                           //
            //--------------------------------------------------------------------------------------------------//

            Console.WriteLine("\n\nДемонстрация автоматической генерации номеров счетов\n");

            // Создаем несколько счетов - номера генерируются автоматически
            BankAccount account1 = new BankAccount();  // Номер сгенерируется автоматически
            account1.SetAccountNumberBalanceTypeScore2(10000.75m, BankScore.Текущий);

            BankAccount account2 = new BankAccount(50000.50m, BankScore.Сберегательный);
            BankAccount account3 = new BankAccount(150000.00m, BankScore.Депозитный);

            // Выводим информацию о всех счетах
            Console.WriteLine("Созданные счета:");
            account1.PrintAccountInfo();
            account2.PrintAccountInfo();
            account3.PrintAccountInfo();

            // Показываем, что номера уникальны
            Console.WriteLine($"\nПоследний использованный номер счета: {BankAccount.GetLastAccountNumber()}");

            // Демонстрация, что следующий счет будет с новым номером
            BankAccount account4 = new BankAccount();
            Console.WriteLine($"\nНовый счет создан с номером: {account4.GetAccountNumber()}");

            //--------------------------------------------------------------------------------------------------//
            //                                         УПРАЖНЕНИЕ 7.3                                           //
            //--------------------------------------------------------------------------------------------------//

            Console.WriteLine("\n\nДемонстрация методов снятия и пополнения счета\n");

            // Создаем счет с начальным балансом
            AccountBankModifical accounttwo = new AccountBankModifical(1000m, BankScore.Текущий);
            accounttwo.PrintAccountInfo();

            Console.WriteLine("\n--- Операции пополнения счета ---");

            // Успешное пополнение
            bool result1 = accounttwo.Deposit(500m);
            Console.WriteLine($"Результат пополнения: {result1}");

            // Неудачное пополнение (отрицательная сумма)
            bool result2 = accounttwo.Withdraw(-100m);
            Console.WriteLine($"Результат пополнения: {result2}");

            Console.WriteLine("\n--- Операции снятия со счета ---");
            // Успешное снятие
            bool result3 = accounttwo.Withdraw(300m);
            Console.WriteLine($"Результат снятия: {result3}");

            // Неудачное снятие (недостаточно средств)
            bool result4 = accounttwo.Withdraw(2000m);
            Console.WriteLine($"Результат снятия: {result4}");

            // Неудачное снятие (отрицательная сумма)
            bool result5 = accounttwo.Withdraw(-50m);
            Console.WriteLine($"Результат снятия: {result5}");

            Console.WriteLine("\n--- Финальное состояние счета ---");
            account.PrintAccountInfo();

            Console.WriteLine("\n--- Демонстрация с исключениями ---");
            try
            {
                accounttwo.DepositWithException(250m);
                accounttwo.WithdrawWithException(150m);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }

            //--------------------------------------------------------------------------------------------------//
            //                                      ДОМАШНЕЕ ЗАДАНИЕ 7.1                                        //
            //--------------------------------------------------------------------------------------------------//

            Console.WriteLine("\n\nДемонстрация работы класса Building\n");

            // Создаем несколько зданий с автоматической генерацией номеров
            DOM building1 = new DOM(45.5, 12, 96, 4);
            DOM building2 = new DOM(25.0, 8, 64, 2);
            DOM building3 = new DOM(75.2, 20, 160, 5);

            // Выводим информацию о первом здании
            building1.PrintBuildingInfo();
            building1.PrintCalculatedInfo();
            Console.WriteLine();

            // Выводим информацию о втором здании
            building2.PrintBuildingInfo();
            building2.PrintCalculatedInfo();
            Console.WriteLine();

            // Демонстрация создания здания через конструктор по умолчанию
            DOM building4 = new DOM();
            building4.SetHeightFloorsApartmentsEntrances(30.0, 9, 72, 3);

            Console.WriteLine("Здание созданное через конструктор по умолчанию:");
            Console.WriteLine(building4.ToString());
            building4.PrintCalculatedInfo();

            // Показываем статистику по номерам зданий
            Console.WriteLine($"\nВсего создано зданий: {DOM.GetLastBuildingNumber()}");
            Console.WriteLine($"Номера созданных зданий: {building1.GetBuildingNumber()}, " + $"{building2.GetBuildingNumber()}, {building3.GetBuildingNumber()}, " + $"{building4.GetBuildingNumber()}");

            // Демонстрация работы отдельных методов вычисления
            Console.WriteLine("\nДополнительные расчеты для первого здания:");
            Console.WriteLine($"Высота этажа: {building1.CalculateFloorHeight()} м");
            Console.WriteLine($"Квартир в подъезде: {building1.CalculateApartmentsPerEntrance()}");
            Console.WriteLine($"Квартир на этаже: {building1.CalculateApartmentsPerFloor()}");
        }
    }
}
