using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_4
{
    internal class IMAXTicket :Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, double price, bool is3D)
            : base(movieName, price)
        {
            Is3D = is3D;
            if (Is3D)
            {
                Price += 30d;
            }
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"IMAX 3D: {(Is3D ? "Yes (+30 EGP)" : "No")}");
        }

        public override string ToString()
        {
            return base.ToString() + $" | Format: {(Is3D ? "3D" : "2D")}";
        }
    }
}
