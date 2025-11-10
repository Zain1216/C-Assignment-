namespace Assignment_2
{
    internal class Program
    {
       
// 1. Abstraction: Base Vehicle Class
public abstract class Vehicle
    {
        // Properties common to all vehicles
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        // Encapsulated property with a protected setter
        public string Color { get; protected set; }

        // Constructor to initialize properties
        protected Vehicle(string make, string model, int year, string color)
        {
            Make = make;
            Model = model;
            Year = year;
            Color = color;
        }

        // Abstract method to be implemented by derived classes
        public abstract void StartEngine();

        // Virtual method that can be overridden by derived classes
        public virtual void Drive(int distance)
        {
            Console.WriteLine($"{Year} {Make} {Model} is driving for {distance} miles.");
        }
    }

    // 2. Inheritance: Specialized Car Class
    public class Car : Vehicle
    {
        // Specific property for Car
        public int Doors { get; set; }

        // Constructor calling the base constructor
        public Car(string make, string model, int year, string color, int doors)
            : base(make, model, year, color)
        {
            Doors = doors;
        }

        // 3. Polymorphism: Overriding abstract method
        public override void StartEngine()
        {
            Console.WriteLine($"The {Color} car's engine starts with a low hum.");
        }

        // 3. Polymorphism: Overriding virtual method
        public override void Drive(int distance)
        {
            Console.WriteLine($"The {Make} {Model} car drives smoothly for {distance} miles.");
        }
    }

    // 2. Inheritance: Specialized Motorcycle Class
    public class Motorcycle : Vehicle
    {
        // Specific property for Motorcycle
        public string Handlebars { get; set; }

        // Constructor calling the base constructor
        public Motorcycle(string make, string model, int year, string color, string handlebars)
            : base(make, model, year, color)
        {
            Handlebars = handlebars;
        }

        // 3. Polymorphism: Overriding abstract method
        public override void StartEngine()
        {
            Console.WriteLine($"The {Color} motorcycle roars to life!");
        }

        // 3. Polymorphism: Overriding virtual method (optional)
        public override void Drive(int distance)
        {
            Console.WriteLine($"The {Make} {Model} motorcycle speeds down the highway for {distance} miles.");
        }
    }

    // Main Program Class
  
    
        static void Main(string[] args)
        {
            // 3. Polymorphism: Collection of Objects
            List<Vehicle> vehicles = new List<Vehicle>
        {
            new Car("Toyota", "Camry", 2022, "Red", 4),
            new Motorcycle("Harley-Davidson", "Street 750", 2021, "Black", "Cruiser"),
            new Car("Tesla", "Model S", 2023, "White", 4),
            new Motorcycle("Kawasaki", "Ninja", 2020, "Green", "Sport")
        };

            Console.WriteLine("Vehicle Simulation:\n");

            // 3. Polymorphism: Runtime Polymorphism
            foreach (var vehicle in vehicles)
            {
                Console.WriteLine($"--- {vehicle.Year} {vehicle.Make} {vehicle.Model} ---");
                vehicle.StartEngine();
                vehicle.Drive(50);
                Console.WriteLine(); // Empty line for better readability
            }

            // Wait for user input before closing
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
