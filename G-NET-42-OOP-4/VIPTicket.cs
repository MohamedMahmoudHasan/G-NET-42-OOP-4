using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_4
{
    internal class VIPTicket :Ticket
    {
        public bool LoungeAccess { get; set; }
        public double ServiceFee { get; set; } = 50d;

        public VIPTicket(string movieName, double price, bool loungeAccess)
            : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
            Price += ServiceFee;
        }
        public override void PrintTicket()
        {
            string Lounge = LoungeAccess ? "Yes" : "No";
            base.PrintTicket();
            Console.WriteLine($"Lounge : {Lounge} | Service Fee: {ServiceFee} EGP");
        }
        public override string ToString()
        {
            string access = LoungeAccess ? "Yes" : "No";
            return base.ToString() + $" | VIP Lounge: {access} | Service Fee: {ServiceFee} EGP";
        }
    }
}
