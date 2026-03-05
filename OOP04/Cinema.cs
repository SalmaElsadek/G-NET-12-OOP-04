using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace OOP02
{
    internal class Cinema
    {
        private TicketDetails[] tickets = new TicketDetails[20]; 
        public string cinemaName {  get; set; }
        private Projector projector=new Projector();
        public void OpenCinema()
        {
            projector.Open();
        }
        public void CloseCinema()
        {
            projector.Close();
        }

        public TicketDetails this[int index]
        {
            get => (index >= 0 && index < tickets.Length) ? tickets[index] : null;
            set { if (index >= 0 && index < tickets.Length) tickets[index] = value; }
        }
        public TicketDetails GetMovieByName(string movieName)
        {
            foreach (var it in tickets)
            {
                if (it != null && it.MovieName.Equals(movieName))
                    return it;
            }
            return null;
        }
        public bool AddTicket(TicketDetails t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllTickets()
        {
            Console.WriteLine("\n========== All Tickets ==========");
            foreach (var t in tickets) { if (t != null) t.PrintTicket(); }
        }
        public static void ProcessTicket(TicketDetails t)
        {
            if (t != null) t.PrintTicket();
        }
    }
    public class Projector
    {
        public void Open() {
            Console.WriteLine($"========== Cinema Opened ==========");
            Console.WriteLine("Projector Started.");
        }
        public void Close() {
            Console.WriteLine($"\n========== Cinema Closed ==========");
            Console.WriteLine("Projector Stopped."); 
        }
    }
}
