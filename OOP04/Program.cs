using OOP02;
using OOP03;

namespace OOP04
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            /*
             Q1
             Static Binding at Compile Time,Used In	Overloading, non-virtual methods	
             Dynamic Binding at Runtime, Used In	Overloading,Overriding, interfaces
             */

            /*
             Q2
            Method overloading:Same method name, different parameter lists — within the same class. Resolved at compile time.
            Method overriding:Derived class overrides a virtual method from the base class using the override keyword.
             */

            /*
             Q3
            virtual:providing a default implementation, but give permission for child classes to change it if they need to.
            override:providing its own version of the virtual method defined in its parent.
            base:Accesses the base class implementation from within the override.
             */
            #endregion
            #region Part02
            Cinema newCinema = new Cinema();
            newCinema.OpenCinema();

            StandardTicket s=new StandardTicket("Inception",150,"A-5");
            VIPTicket v = new VIPTicket("Avengers", 200, true);
            IMAXTicket i = new IMAXTicket("Dune", 180, false);
            newCinema.AddTicket(s);
            newCinema.AddTicket(v);
            newCinema.AddTicket(i);

            Console.WriteLine("\n========== SetPrice Test ==========");
            Console.WriteLine($"Setting price directly: {s.SetPrice(150)}");
            Console.WriteLine($"Setting price with multiplier: 100 x 1.5 = {s.SetPrice(100, 1.5)}");

            newCinema.PrintAllTickets();
            Console.WriteLine("\n========== Process Single Ticket ==========");
            Cinema.ProcessTicket(v);

            newCinema.CloseCinema();
            #endregion

        }
    }
}