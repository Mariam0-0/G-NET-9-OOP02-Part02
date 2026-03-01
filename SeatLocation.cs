using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_OOP02_Part02
{
    internal struct SeatLocation
    {
        public char Row { get; set; }
        public int Number { get; set; }
        public SeatLocation(char row, int num)
        {
            Row = row;
            Number = num;
        }
        public override string ToString()
        {
            return $"{char.ToUpper(Row)}{Number}";
        }

    }
}
