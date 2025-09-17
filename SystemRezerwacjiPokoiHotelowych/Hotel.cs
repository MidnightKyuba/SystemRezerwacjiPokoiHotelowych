using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
namespace SystemRezerwacjiPokoiHotelowych
{

    [DataContract]
    class Hotel
    {
        [DataMember]
        public Hours hotelhours { get; set; }
        [DataMember]
        public Finances hotelFinances { get; set; }
        [DataMember]
        public RoomsList rooms { get; set; }
        [DataMember]
        public GuestsList guests { get; set; }
        [DataMember]
        private string hotelName { get; set; }
        private string HotelName 
        { get 
            {
                StringBuilder sb = new StringBuilder();
                for(int i = 0; i < (this.rooms.GetRoomsInFloor()+
                    (this.rooms.GetRoomsInFloor() / 5)-1)/2-this.hotelName.Length/2; i++) 
                {
                    sb.Append("-");
                }
                sb.Append(this.hotelName);
                for (int i = 0; i < (this.rooms.GetRoomsInFloor() + 
                    (this.rooms.GetRoomsInFloor() / 5) - 1) / 2 - this.hotelName.Length / 2
                    ; i++)
                {
                    sb.Append("-");
                }
                return sb.ToString();
            }
            set 
            {
                HotelName = hotelName;
            }
        }

        public Hotel(int hotelDayStart, int hotelDayEnd, int floors, int roomsInFloor, string hotelName,
            double priceForBed, double accountBalance) 
        {
            this.hotelFinances = new Finances(accountBalance, priceForBed);
            this.hotelhours = new Hours(hotelDayStart, hotelDayEnd);
            this.hotelName = hotelName;
            this.guests = new GuestsList();
            this.rooms = new RoomsList(floors, roomsInFloor);
        }
        public Hotel(Hotel hotel) 
        {

            this.hotelFinances = new Finances(hotel.hotelFinances.GetAccountBalance(), 
                hotel.hotelFinances.GetPriceForBed());
            this.hotelhours = new Hours(hotel.hotelhours.GetHotelDayStart(), 
                hotel.hotelhours.GetHotelDayEnd());
            this.hotelName = hotel.hotelName;
            this.guests = new GuestsList(hotel.guests);
            this.rooms = new RoomsList(hotel.rooms);
        }
        public override string ToString() 
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(this.HotelName+"\n");
            for (int i = this.rooms.GetFloors()-1; i >= 0; i--)
            {
                for (int j = 0; j < this.rooms.GetRoomsInFloor(); j++)
                {
                    if (this.rooms.IfReserved(i,j)) 
                    {
                        sb.Append("X");
                    }
                    else 
                    {
                        sb.Append("O");
                    }
                    if(j%5 == 4) 
                    {
                        sb.Append(" ");
                    }
                }
                sb.Append("\n");
            }
            return sb.ToString();
        }
        public string ToString(DateTime arrival, DateTime depature)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(this.HotelName + "\n");
            for (int i = this.rooms.GetFloors() - 1; i >= 0; i--)
            {
                for (int j = 0; j < this.rooms.GetRoomsInFloor(); j++)
                {
                    if (this.rooms.IfReservedInTime(i,j,arrival, depature)) 
                    {
                        sb.Append("X");
                    }
                    else
                    {
                        sb.Append("O");
                    }
                    if (j % 5 == 4)
                    {
                        sb.Append(" ");
                    }
                }
                sb.Append("\n");
            }
            return sb.ToString();
        }
        public string GetNormalHotelName() 
        {
            return this.hotelName;
        }
        public int HowManyRooms() 
        {
            return this.rooms.GetFloors() * this.rooms.GetRoomsInFloor();
        }
        public bool Equals(Hotel hotel) 
        {
            return this.hotelhours.Equals(hotel.hotelhours) 
                && this.hotelName == hotel.hotelName
                && this.hotelFinances.Equals(hotel.hotelFinances)
                && this.rooms.Equals(hotel.rooms) && this.guests.Equals(hotel.guests);
        }
    }
}
