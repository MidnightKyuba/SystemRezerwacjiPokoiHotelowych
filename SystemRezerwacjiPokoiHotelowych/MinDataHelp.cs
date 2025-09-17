using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiPokoiHotelowych
{
    class MinDataHelp
    {
        DateTime arrival { get; set; } 
        DateTime depature { get; set; } 
        int numberOfGuest { get; set; }
        public MinDataHelp(DateTime arrival, DateTime depature, int numberOfGuest) 
        {
            this.arrival = arrival;
            this.depature = depature;
            this.numberOfGuest = numberOfGuest;
        }
        public int GetNumberOfGuest() 
        {
            return this.numberOfGuest;
        }
        public DateTime GetArrival() 
        {
            return this.arrival;
        }
        public DateTime GetDepature() 
        {
            return this.depature;
        }
    }
}
