using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    public class Bus : Vehicle
    {
        public int PassengerCount { get; set; }
        public Bus(int year, string color, int passengerCount)
            : base(year, color)
        {
            PassengerCount = passengerCount;
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"Bus: Year: {Year}, Color: {Color}, PassengerCount: {PassengerCount}");

        }
    }
}