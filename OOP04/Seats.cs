using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP02
{
    public struct SeatLocation
    {
        public char Row;
        public int Number;
        public override string ToString() => $"{Row}{Number}";
    }
}
