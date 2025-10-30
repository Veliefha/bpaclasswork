using System.Reflection.Metadata;
namespace ConsoleApp16
{
    public class Program
    {
        static void Main(String[] args)
        {
            Vehicle[] vehicles = new Vehicle[]
            {
                new Car(2023, "Red", "Toyota", "Corolla", 220),
                new Bus(2020, "Yellow", 50),
                new Car(2022, "Blue", "BMW", "X5", 240)
            };


            foreach (var vehicle in vehicles)
            {
                vehicle.ShowInfo();
            }
        }
    }
}