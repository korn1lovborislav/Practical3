namespace DeliverySystem
{
    public class Scooter : Vehicle
    {
        // Батарея - ємність
        private int batteryCapacity;
        // Заряд батареї
        private double batteryLevel;

        // Конструктор скутера
        public Scooter(string brand, int year, double mileage, int batteryCapacity)
            : base(brand, year, mileage, 45.0)  // швидкість скутера 45
        {
            this.batteryCapacity = batteryCapacity;
            this.batteryLevel = 100.0;  // початковий заряд
        }

        // Інформація про скутер
        public override string GetInfo()
        {
            string result = $"Scooter: {brand} ({year})";
            result += $", Battery: {batteryLevel}%";
            result += $" of {batteryCapacity}Ah";
            return result;
        }

        // Рух скутера
        public override void Move(double distance)
        {
            base.Move(distance);  // виклик батьківського методу
            double batteryUsed = distance * 0.5;  // витрата батареї
            batteryLevel = batteryLevel - batteryUsed;  // зменшуємо заряд
            if (batteryLevel < 0.0)
            {
                batteryLevel = 0.0;  // не може бути від'ємним
            }
        }

        // Зарядка скутера
        public void Charge()
        {
            batteryLevel = 100.0;  // повний заряд
            Console.WriteLine($"{brand} has been fully charged.");
            // Console.WriteLine($"Battery after charge: {batteryLevel}%");
        }
    }
}