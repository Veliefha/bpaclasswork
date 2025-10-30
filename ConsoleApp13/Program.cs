/*Enum istifadə edərək sifarişin statusuna görə fərqli mesajları ekrana çıxarmaq.

OrderStatus adlı bir yarat:

Pending = 1

Processing = 2

Shipped = 3

Delivered = 4

Cancelled = 5
Order adlı bir Class yarat:

Property-lər:Id,CustomerName,Status
  DisplayStatusMessage() adlı bir yaz.

Bu metod switch istifadə etsin və statusa görə aşağıdakı mesajlardan birini ekrana yazsın:

Pending → "Sifariş qəbul olundu, emal gözləyir."

Processing → "Sifariş hazırda emal olunur."

Shipped → "Sifariş göndərildi, yoldadır."

Delivered → "Sifariş müştəriyə çatdı."

Cancelled → "Sifariş ləğv edildi."

*/
using System;
using System.Net.NetworkInformation;

namespace ConsoleApp13
{
    public class Program
    {
        static void Main()
        {
            Order order1 = new Order
            {
                Id = 1,
                CustomerName = "Faxriyya",
                Status = OrderStatus.Processing,
            };
            order1.DisplayStatusMessage();
        }
    }
}


    
