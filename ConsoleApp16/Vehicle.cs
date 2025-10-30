using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    public abstract class Vehicle
    {
        public string Color { get; set; }
        public int Year { get; set; }
        public Vehicle(int year, string color)
        {
            Year = year;
            Color = color;
        }
        public abstract void ShowInfo();
    }
}