using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    public class Car : Vehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int MaxSpeed { get; set; }
        public Car(int year, string color, string brand, string model, int maxSpeed)
            : base(year, color)
        {
            Brand = brand;
            Model = model;
            MaxSpeed = maxSpeed;
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"Car: {Brand} {Model}, Year: {Year}, Color: {Color}, MaxSpeed: {MaxSpeed}");
        }
    }
}