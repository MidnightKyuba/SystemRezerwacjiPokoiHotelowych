using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

namespace SystemRezerwacjiPokoiHotelowych
{
    [DataContract(Name ="Guest")]
    [KnownType(typeof(GuestVIP))]
    class Guest
    {
        [DataMember]
        private int numberOfGuest { get; set; }
        [DataMember]
        private string name { get; set; }
        [DataMember]
        private string surname { get; set; }
        public Guest(int numberOfGuest, string name, string surname) 
        {
            this.numberOfGuest = numberOfGuest;
            this.name = name;
            this.surname = surname;
        }
        public int GetNumberOfGuest() 
        {
            return this.numberOfGuest;
        }
        public string GetName() 
        {
            return this.name;
        }
        public string GetSurname() 
        {
            return this.surname;
        }
        public void SetSurname(string surname) 
        {
            this.surname = surname;
        }
        public virtual double TotalPrice(int numbersOfBedsInRoom, double priceForBed) 
        {
            double price = numbersOfBedsInRoom * priceForBed;
            return Math.Round(price,2);
        }
        public virtual void ShowInfo() 
        {
            Console.Clear();
            Console.WriteLine("Dane gościa numer {0}:",this.numberOfGuest);
            Console.WriteLine("Imie: {0}",this.name);
            Console.WriteLine("Nazwisko: {0}", this.surname);
        }
        public bool Equals(Guest guest) 
        {
            if(this.numberOfGuest == guest.numberOfGuest) 
            {
                if (this.name == guest.name) 
                {
                    if(this.surname == guest.surname) 
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
