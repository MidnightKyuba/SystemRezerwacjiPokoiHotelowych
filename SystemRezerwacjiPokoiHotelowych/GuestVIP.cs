using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

namespace SystemRezerwacjiPokoiHotelowych
{
    enum VIPClass
    {
        Silver,
        Gold,
        Platinum,
        Diamond
    }
    [DataContract(Name="GuestVIP")]
    class GuestVIP : Guest
    {
        [DataMember]
        private VIPClass classVIP { get; set; } 
        public GuestVIP(int numberOfGuest, string name, string surname, VIPClass classVIP) : 
            base(numberOfGuest, name, surname)
        {
            this.classVIP = classVIP;
        }
        public GuestVIP(Guest guest, VIPClass classVIP) : 
            base(guest.GetNumberOfGuest(),guest.GetName(),guest.GetSurname())
        {
            this.classVIP = classVIP;
        }
        public VIPClass GetClassVIP() 
        {
            return classVIP;
        }
        public void SetClassVIP(VIPClass classVIP) 
        {
            this.classVIP = classVIP;
        }
        public override double TotalPrice(int numbersOfBedsInRoom, double priceForBed) 
        {
            switch ((int) this.classVIP) 
            {
                case 0:
                    return Math.Round(base.TotalPrice(numbersOfBedsInRoom, priceForBed) * 0.9,2);
                case 1:
                    return Math.Round(base.TotalPrice(numbersOfBedsInRoom, priceForBed) * 0.8, 2);
                case 2:
                    return Math.Round(base.TotalPrice(numbersOfBedsInRoom, priceForBed) * 0.7, 2);
                default:
                    return Math.Round(base.TotalPrice(numbersOfBedsInRoom, priceForBed) * 0.6, 2);
            }
        }
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine("Klasa VIP: {0}", this.classVIP);
        }
        public bool Equals(GuestVIP guestVIP) 
        {
            return base.Equals(guestVIP) && this.classVIP == guestVIP.classVIP;
        }
    }
}
