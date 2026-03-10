using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_4
{
    internal class Cinema
    {
        public string CinemaName { get; set; }
        private Projector _projector;
        private Ticket[] _tickets;    
        private int _ticketCount = 0; 

        public Cinema(string name)
        {
            CinemaName = name;
            _projector = new Projector();   
            _tickets = new Ticket[20];    
        }


        public void AddTicket(Ticket t)
        {
            if (_ticketCount < 20)
            {
                _tickets[_ticketCount] = t;
                _ticketCount++;
            }
            
        }


        public void PrintAllTickets()
        {
            Console.WriteLine($"--- Tickets for {CinemaName} ---");
            for (int i = 0; i < _ticketCount; i++)
            {
                _tickets[i].PrintTicket();
                Console.WriteLine("-----------------------------");
            }
        }
        public void OpenCinema()
        {
            _projector.Start();
            Console.WriteLine($" Projector Started.");
        }

        public void CloseCinema()
        {
            _projector.Stop();
            Console.WriteLine($"Projector Stopped");
        }
        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine(">>> Processing Ticket Information:");
            t.PrintTicket();
        }
    }

}
