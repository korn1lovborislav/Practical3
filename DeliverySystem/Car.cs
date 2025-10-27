namespace DeliverySystem
{
    public class Car : Vehicle
    {
        // Кількість дверей
        protected int doors;
        // Рівень палива
        protected double fuelLevel;

        // Конструктор автомобіля
        public Car(string brand, int year, double mileage, int doors)
            : base(brand, year, mileage, 180.0)  // швидкість 180
        {
            this.doors = doors;  // зберігаємо двері
            this.fuelLevel = 50.0;  // початкове паливо
        }

        // Отримати інформацію про авто
        public override string GetInfo()
        {
            return $"Car: {brand} ({year}), Doors: {doors}, Fuel: {fuelLevel}L";
        }

        // Рух автомобіля
        public override void Move(double distance)
        {
            double startFuel = fuelLevel;  // паливо до руху
            base.Move(distance);
            double fuelConsumption = distance * 0.1;  // витрата палива
            fuelLevel = fuelLevel - fuelConsumption;  // віднімаємо
            if (fuelLevel < 0.0)
            {
                fuelLevel = 0.0;  // не може бути менше нуля
            }
            // Console.WriteLine($"Fuel used: {fuelConsumption}L");
        }

        // Заправка автомобіля
        public void Refuel(double liters)
        {
            fuelLevel += liters;  // додаємо паливо
            if (fuelLevel > 50.0)
            {
                fuelLevel = 50.0;  // максимум 50 літрів
            }
        }
    }
}