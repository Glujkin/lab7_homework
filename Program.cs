using System;

namespace lab7_homework
{
    public class Book
    {
        public string Title;
        public string Author;
        public int Year;
        public bool IsAvailable;

        public Book()
        {
            Title = "Неизвестно";
            Author = "Неизвестен";
            Year = 0;
            IsAvailable = false;
        }

        public Book(string title, string author, int year, bool isAvailable)
        {
            this.Title = title;
            this.Author = author;
            this.Year = year;
            this.IsAvailable = isAvailable;
        }

        public void PrintInfo()
        {
            string availability = IsAvailable ? "Да" : "Нет";
            Console.WriteLine($"Название: \"{Title}\", Автор: {Author}, Год: {Year}, Доступна: {availability}");
        }
    }

    public class BankAccount
    {
        public string AccountNumber;
        private decimal balance;

        public BankAccount(string accountNumber)
        {
            this.AccountNumber = accountNumber;
            this.balance = 0m;
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                this.balance += amount;
                Console.WriteLine($"Пополнение: {amount}Р");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= this.balance)
            {
                this.balance -= amount;
                Console.WriteLine($"Снятие: {amount}Р");
            }
            else
            {
                Console.WriteLine("Недостаточно средств!");
            }
        }

        public void PrintBalance()
        {
            Console.WriteLine($"Текущий баланс: {this.balance}Р");
        }
    }

    public class Car
    {
        public string Model;
        public int Speed;
        public int MaxSpeed;

        public Car(string model, int maxSpeed)
        {
            this.Model = model;
            this.MaxSpeed = maxSpeed;
            this.Speed = 0;
        }

        public void Accelerate(int delta)
        {
            this.Speed += delta;
            if (this.Speed > this.MaxSpeed)
            {
                this.Speed = this.MaxSpeed;
            }
            Console.WriteLine($"Ускорение на {delta} км/ч");
        }

        public void Brake()
        {
            this.Speed = 0;
            Console.WriteLine("Торможение до полной остановки");
        }

        public void PrintSpeed()
        {
            Console.WriteLine($"Модель: {Model}, Текущая скорость: {Speed} км/ч");
        }
    }

    public class Dice
    {
        private int _sides;
        private static Random random = new Random();

        public Dice(int sides = 6)
        {
            this._sides = sides;
        }

        public int Roll()
        {
            return random.Next(1, _sides + 1);
        }
    }

    public class Character
    {
        public int Health;
        public int Mana;

        public Character(int health, int mana)
        {
            this.Health = health;
            this.Mana = mana;
        }

        public void Attack()
        {
            Console.WriteLine($"Персонаж атакует! Здоровье: {Health}, Мана: {Mana}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Book book1 = new Book();
            Book book2 = new Book("Война и мир", "Толстой", 1869, true);
            book1.PrintInfo();
            book2.PrintInfo();

            Console.WriteLine();

            BankAccount account = new BankAccount("123456789");
            account.Deposit(1000m);
            account.Withdraw(500m);
            account.PrintBalance();

            Console.WriteLine();

            Car car = new Car("Porshe panamera turbo s", 250);
            car.PrintSpeed();
            car.Accelerate(120);
            car.PrintSpeed();
            car.Brake();
            car.PrintSpeed();

            Console.WriteLine();

            Dice dice6 = new Dice();
            Dice dice12 = new Dice(12);

            Console.Write("6-гранный кубик: ");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(dice6.Roll() + (i < 2 ? ", " : ""));
            }

            Console.Write("\n12-гранный кубик: ");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(dice12.Roll() + (i < 2 ? ", " : ""));
            }
            Console.WriteLine();

            Console.WriteLine();

            Character warrior = new Character(100, 20);
            Character mage = new Character(60, 100);
            Character archer = new Character(80, 40);

            warrior.Attack();
            mage.Attack();
            archer.Attack();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
