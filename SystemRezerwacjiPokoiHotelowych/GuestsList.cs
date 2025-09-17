using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiPokoiHotelowych
{
    [DataContract]
    class GuestsList
    {
        [DataMember]
        private List<Guest> guests { get; set; }
        public GuestsList() 
        {
            this.guests = new List<Guest>();
        }
        public GuestsList(GuestsList guestsList) 
        {
            this.guests = new List<Guest>();
            foreach(Guest guest in guestsList.guests) 
            {
                this.guests.Add(guest);
            }
        }
        public void AddNewGuest(Guest guest)
        {
            guests.Add(guest);
        }
        public Guest FindGuest(int numberOfGuest)
        {
            Guest result = null;
            foreach (Guest guest in guests)
            {
                if (guest.GetNumberOfGuest() == numberOfGuest)
                {
                    result = guest;
                    break;
                }
            }
            return result;
        }
        public void ShowGuest(int numberOfGuest)
        {
            FindGuest(numberOfGuest).ShowInfo();
        }
        public int HowManyGuests() 
        {
            return guests.Count;
        }
        public void ChangeToVIP(int numberOfGuest, VIPClass classVIP)
        {
            GuestVIP newGuest = new GuestVIP(FindGuest(numberOfGuest), classVIP);
            guests.Remove(FindGuest(numberOfGuest));
            guests.Add(newGuest);
            guests.Sort((g1, g2) => 
            { return g1.GetNumberOfGuest().CompareTo(g2.GetNumberOfGuest()); 
            });
        }
        public void ChangeSurname(string newSurname, int numberOfGuest) 
        {
            FindGuest(numberOfGuest).SetSurname(newSurname);
        }
        public bool Equals(GuestsList guests) 
        {
            if (this.guests.Count == guests.guests.Count && this.guests.Count != 0)
            {
                this.guests.Sort((g1, g2) => 
                { return g1.GetNumberOfGuest().CompareTo(g2.GetNumberOfGuest()); 
                });
                guests.guests.Sort((g1, g2) => 
                { return g1.GetNumberOfGuest().CompareTo(g2.GetNumberOfGuest()); 
                });
                for(int i = 0; i < this.guests.Count; i++) 
                {
                    if (!this.FindGuest(i + 1).Equals(guests.FindGuest(i + 1))) 
                    {
                        return false;
                    }
                }
                return true;
            }
            else if(this.guests.Count == guests.guests.Count && this.guests.Count == 0) 
            {
                return true;
            }
            return false;
        }
    }
}
