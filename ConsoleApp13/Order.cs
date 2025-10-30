using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public OrderStatus Status { get; set; }
        public void DisplayStatusMessage()
        {
            switch (Status)
            {
                case OrderStatus.Pending:
                    Console.WriteLine("Sifariş qəbul olundu, emal gözləyir.");
                    break;
                case OrderStatus.Processing:
                    Console.WriteLine("Sifariş hazırda emal olunur.");
                    break;
                case OrderStatus.Shipped:
                    Console.WriteLine("Sifariş göndərildi, yoldadır.");
                    break;
                case OrderStatus.Delivered:
                    Console.WriteLine("Sifariş müştəriyə çatdı.");
                    break;
                case OrderStatus.Cancelled:
                    Console.WriteLine("Sifariş ləğv edildi.");
                    break;
            }
        }
    }
}
