using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiPokoiHotelowych
{
    [DataContract]
    class Hours
    {
        [DataMember]
        private int hotelDayStart { get; set; }
        [DataMember]
        private int hotelDayEnd { get; set; }

        public Hours(int hotelDayStart, int hotelDayEnd)
        {
            this.hotelDayStart = hotelDayStart;
            this.hotelDayEnd = hotelDayEnd;
        }
        public int GetHotelDayStart()
        {
            return this.hotelDayStart;
        }
        public int GetHotelDayEnd() 
        {
            return this.hotelDayEnd;
        }
        public bool Equals(Hours hours) 
        {
            return this.hotelDayEnd == hours.hotelDayEnd 
                && this.hotelDayStart == hours.hotelDayStart;
        }
    }
}
