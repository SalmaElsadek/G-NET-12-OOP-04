using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace OOP02
{
    public class TicketDetails
    {
        private string movieName;
        public TicketType type;
        public SeatLocation seat;
        private double price;
        private static int ticketCounter = 0;
        public int TicketId{ get; }
        public string MovieName {  get; set; }
        
        public double Price
        {
            get => price;
            set { if (value > 0) price = value; }
        }
        public TicketType Type { get; set; } 
        public SeatLocation Seat { get; set; }
        public TicketDetails(string movieName, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }
        public virtual double PriceAfterTax => Price * 1.14;
        public double SetPrice(double newPrice)
        {
            price = newPrice;
            return price;
        }
        public double SetPrice(double newPrice,double m)
        {
            price = newPrice*m;
            return price;
        }
        public static int TotalTicketsSold()
        {
            return ticketCounter;
        }
        public override string ToString()
        {
            return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
        }
        public virtual void PrintTicket()
        {
           Console.Write($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP");
    }
    }
    public static class BookingHelper 
    {
        private static int _refCnt = 0;
        public static string BookingReference() => $"BK-{++_refCnt}";
        public static decimal GroupDiscount(int count, decimal price) => (count >= 5) ? (count * price) * 0.9m : (count * price);
    }
}
