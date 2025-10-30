/*Bir MessageSender abstrakt class-ı olur və onun MessageSender-dən miras alan zaman mütləq override edilməsi lazım olan bir 
 * SendMessage methodu olur.
Bir EmailSender class-ı olur və MessageSender-dən miras alıb SendMessage methodunu özünə uyğun override edir.
Bir SmsSender class-ı olur və MessageSender-dən miras alıb SendMessage methodunu özünə uyğun override edir.

Program class-ında bir menu olacaq1. Send message by email2. Send message by sms0. Quit
İstifadəçi 1 yazıb enter-ə click-ləsə Email ilə mesaj göndərilməlidi.İstifadəçi 2 yazıb enter-ə click-ləsə Sms ilə mesaj göndərilməlidi.
İstifadəçi 0 yazıb enter-ə click-ləsə proqram sonlanmalıdı.
*/
// Program.cs

using System;

namespace ConsoleApp15
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("------ MENU ------");
                Console.WriteLine("1. Send message by email");
                Console.WriteLine("2. Send message by sms");
                Console.WriteLine("0. Quit");
                Console.Write("Seciminizi daxil edin: ");

                string choice = Console.ReadLine();

                if (choice == "0")
                {
                    Console.WriteLine("Proqram sonlandirilir...");
                    break;
                }

                Console.Write("Gonderilecek mesaji yazin: ");
                string message = Console.ReadLine();

                MessageSender sender = null;

                switch (choice)
                {
                    case "1":
                        sender = new EmailSender();
                        break;
                    case "2":
                        sender = new SmsSender();
                        break;
                    default:
                        Console.WriteLine("Yeniden cehd edin.");
                        continue;
                }

                sender.SendMessage(message);
                Console.WriteLine("------------------------\n");
            }
        }
    }
}