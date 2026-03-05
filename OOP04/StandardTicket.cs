using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using OOP02;

namespace OOP03
{
    public class StandardTicket : TicketDetails
    {
        public string seatNum { get; set; }
        public StandardTicket(string movieName, double price, string seat) : base(movieName, price)
        {
            this.seatNum = seat;
        }
        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($" | Seat: {seatNum}");
        }
    }
    public class VIPTicket : TicketDetails
    {
        public bool LoungeAccess { get; set; }
        public double ServiceFee { get; } = 50;

        public VIPTicket(string movieName, double price, bool lounge): base(movieName, price) { 
            LoungeAccess = lounge;
        }
        public override double PriceAfterTax => (Price + ServiceFee) * 1.14;
        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP");
        }
    }
    public class IMAXTicket : TicketDetails
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, double price, bool is3D) : base(movieName, price){
            Is3D = is3D;
        }

        public override double PriceAfterTax
        {
            get
            {
                double baseTaxed = base.PriceAfterTax;
                return  Is3D ? baseTaxed + 30 : baseTaxed;
            }
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($" | IMAX 3D: {(Is3D ? "Yes" : "No")}");
        }
    }
}
