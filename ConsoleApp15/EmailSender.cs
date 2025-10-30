using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    public class EmailSender : MessageSender
    {
        public override void SendMessage(string message)
        {
            Console.WriteLine($"Mesaj gonderildi:{message}");
        }
    }
}