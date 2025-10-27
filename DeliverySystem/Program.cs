using System;

namespace DeliverySystem
{
    public class Program
    {
        // Допоміжний метод для виводу інфо
        private static void PrintVehicleInfo(Vehicle vehicle)
        {
            Console.WriteLine(vehicle.GetInfo());
        }

        // Головний метод
        public static void Main()
        {
            // Створюємо транспортні засоби
            Vehicle scooter = new Scooter("Xiaomi", 2023, 1200.0, 30);
            Vehicle car = new Car("Toyota", 2021, 34000.0, 4);
            Vehicle van = new Van("Ford", 2020, 56000.0, 5, 1000.0);

            // Працюємо з скутером
            Console.WriteLine(scooter.GetInfo());
            Console.WriteLine($"Max speed: {scooter.GetMaxSpeed()} km/h");
            scooter.Move(20.0);
            ((Scooter)scooter).Charge();  // приводимо тип

            Console.WriteLine();  // пустий рядок

            // Працюємо з автомобілем
            PrintVehicleInfo(car);  // використовуємо допоміжний метод
            Console.WriteLine($"Max speed: {car.GetMaxSpeed()} km/h");
            car.Move(50.0);

            Console.WriteLine();  // пустий рядок

            // Працюємо з фургоном
            Console.WriteLine(van.GetInfo());
            Console.WriteLine($"Max speed: {van.GetMaxSpeed()} km/h");
            ((Van)van).LoadCargo(800.0);  // завантажуємо
            Console.WriteLine(van.GetInfo());
            ((Van)van).LoadCargo(300.0);  // намагаємось перевантажити
            ((Van)van).UnloadCargo();  // розвантажуємо

            Console.ReadLine();  // чекаємо натискання
        }
    }
}