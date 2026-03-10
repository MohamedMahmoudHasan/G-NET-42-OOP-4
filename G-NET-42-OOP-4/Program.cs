namespace G_NET_42_OOP_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Cinema cinema = new Cinema("G-NET Screen");
            Console.WriteLine("========== Cinema Opened ==========");
            cinema.OpenCinema();

            
            StandardTicket s = new StandardTicket("Inception", 150, "B-12");
            VIPTicket v = new VIPTicket("Avengers", 150, true);
            IMAXTicket i = new IMAXTicket("Interstellar", 180, false);

            
            Console.WriteLine("\n--- Testing SetPrice Overloading ---");
            s.SetPrice(150); 
            Console.WriteLine($"Standard Price after direct set: {s.Price}");

            s.SetPrice(100, 1.5d);
            Console.WriteLine($"Standard Price after multiplier: {s.Price}\n");


            cinema.AddTicket(s);
            cinema.AddTicket(v);
            cinema.AddTicket(i);

            Console.WriteLine("\n========== Printing All Tickets (Cinema) ==========");
            cinema.PrintAllTickets();

            
            Console.WriteLine("\n========== Testing ProcessTicket (Static) ==========");
            ProcessTicket(v);
            Console.WriteLine();
            Console.WriteLine("========== Cinema Closed ==========");
            cinema.CloseCinema();
        }

        public static void ProcessTicket(Ticket t)
        {
            t.PrintTicket();
        }
    }
}
