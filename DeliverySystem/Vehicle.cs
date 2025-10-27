using System;

namespace DeliverySystem
{
    public class Vehicle
    {
        // Поля для транспорту - робив по завданню
        protected string brand;
        protected int year;
        protected double mileage;
        protected double maxSpeed;

        // Конструктор - ініціалізація полів
        public Vehicle(string brand, int year, double mileage, double maxSpeed)
        {
            this.brand = brand;  // марка
            this.year = year;    // рік
            this.mileage = mileage;  // пробіг
            this.maxSpeed = maxSpeed;  // швидкість
        }

        // Метод для інформації про транспорт
        public virtual string GetInfo()
        {
            return $"{brand} ({year}), Mileage: {mileage} km";
        }

        // Швидкість - повертаємо значення
        public virtual double GetMaxSpeed()
        {
            return maxSpeed;  // повертаємо швидкість
        }

        // Рух транспорту
        public virtual void Move(double distance)
        {
            double oldMileage = mileage;  // було до руху
            mileage = mileage + distance;  // збільшуємо пробіг
            Console.WriteLine($"{brand} drove {distance} km.");
            // Для перевірки: Console.WriteLine($"Old mileage: {oldMileage}, New: {mileage}");
        }
    }
}