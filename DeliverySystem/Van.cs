namespace DeliverySystem
{
    public class Van : Car
    {
        // Місткість фургона
        private double loadCapacity;
        // Поточний вантаж
        private double currentLoad;

        // Конструктор фургона
        public Van(string brand, int year, double mileage, int doors, double loadCapacity)
            : base(brand, year, mileage, doors)
        {
            this.loadCapacity = loadCapacity;
            this.currentLoad = 0.0;  // початковий вантаж
            this.maxSpeed = 140.0;  // швидкість фургона
        }

        // Інформація про фургон
        public override string GetInfo()
        {
            string vanInfo = $"Van: {brand} ({year})";
            vanInfo += $", Doors: {doors}";
            vanInfo += $", Load: {currentLoad}/{loadCapacity}kg";
            vanInfo += $", Fuel: {fuelLevel}L";
            return vanInfo;
        }

        // Завантажити вантаж
        public void LoadCargo(double weight)
        {
            if (currentLoad + weight <= loadCapacity)  // перевірка місткості
            {
                currentLoad += weight;  // додаємо вантаж
                Console.WriteLine($"{weight} kg loaded into the van.");
            }
            else
            {
                Console.WriteLine("Too heavy! Cannot load more cargo.");
            }
        }

        // Розвантажити фургон
        public void UnloadCargo()
        {
            currentLoad = 0.0;  // обнуляємо вантаж
            Console.WriteLine("Van unloaded.");
        }
    }
}