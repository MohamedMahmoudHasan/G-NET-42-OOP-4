using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_4
{
    public enum TicketType
    {
        Standard,
        VIP,
        IMAX
    }

    public struct Seat
    {
        public char Row { get; set; }
        public int Number { get; set; }

        public Seat(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString()
        {
            return $"{Row}-{Number}";
        }
    }
    internal class Ticket
    {
        private static int ticketCounter = 0;
        public int TicketId { get; private set; }

        //public string MovieName { get; set; }
        public string movieName;
        public string MovieName
        {
            get => movieName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    movieName = value;
            }
        }
        public TicketType Type { get; set; }
        public Seat Seat { get; set; }

        //private double Price;
        private double price;

        public double Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;
            }
        }
        

        public double PriceAfterTax
        {
            get => Price * 1.14; // 14% tax
        }

        public Ticket(string _MovieName, TicketType _Type, Seat _Seat, double _Price)
        {
            ticketCounter++;
            TicketId = ticketCounter;
            MovieName = _MovieName;
            Type = _Type;
            Seat = _Seat;
            Price = _Price;
        }

        public Ticket(string movieName): this(movieName, TicketType.Standard, new Seat('A', 1), 50){}

        public Ticket(string movieName, double price)
        {
            MovieName = movieName;
            Price = price;

            // هنا بنزود العداد ونثبته للتذكرة دي
            ticketCounter++;
            TicketId = ticketCounter;
        }
        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
        public double CalcTotal(double taxPercent)
        {
            double taxAmount = Price * taxPercent / 100;
            return Price + taxAmount;
        }

        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
        }

        //public void PrintTicket()
        //{

        //    Console.WriteLine($"Movie: {MovieName}");
        //    Console.WriteLine($"Type: {Type}");
        //    Console.WriteLine($"Seat: {Seat}");
        //    Console.WriteLine($"Price: {Price:F2}");
        //    Console.WriteLine($"Total (14% tax): {CalcTotal(14):F2}");
        //    Console.WriteLine("========================");
        //}

        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket: #{TicketId} | {MovieName} | Price: {Price:F2} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }

        public void SetPrice(double newPrice)
        {
            Price = newPrice;
        }
        public void SetPrice(double basePrice, double multiplier)
        {
            Price = basePrice * multiplier;
        }

        public override string ToString()
        {
            return $"Ticket: #{TicketId} | {MovieName} | Price: {Price:F2} EGP | After Tax: {PriceAfterTax:F2} EGP";
        }

    }
}
