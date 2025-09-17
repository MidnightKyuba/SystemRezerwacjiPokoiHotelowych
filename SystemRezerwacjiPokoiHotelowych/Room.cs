using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

namespace SystemRezerwacjiPokoiHotelowych
{
    [DataContract]
    class Room
    {
        [DataMember]
        private int number { get; set; }
        [DataMember]
        private int howManyBeds { get; set; }
        [DataMember]
        private List<(DateTime arrival, DateTime depature, int numberOfGuest, 
            bool ifPay, double price)> reservations { get; set; }
        public Room(int number, int howManyBeds) : 
            this(number, howManyBeds, new List<(DateTime arrival, DateTime depature,
                int numberOfGuest, bool ifPay, double price)>())
        {
        }
        public Room(int number, int howManyBeds, List<(DateTime arrival, DateTime depature,
            int numberOfGuest, bool ifPay, double price)> reservations)
        {
            this.number = number;
            this.howManyBeds = howManyBeds;
            this.reservations = reservations;
            this.reservations.Sort();
        }
        public int GetNumber() 
        {
            return this.number;
        }
        public int GetHowManyBeds() 
        {
            return this.howManyBeds;
        }
        public void AddReservation(MinDataHelp minDataHelp, double price) 
        {
            this.reservations.Add((minDataHelp.GetArrival(), minDataHelp.GetDepature(),
                minDataHelp.GetNumberOfGuest(), false, price));
            this.reservations.Sort();
        }
        public void RemoveReservation(MinDataHelp minDataHelp) 
        {
            foreach((DateTime arrival, DateTime depature, int numberOfGuest, 
                bool ifPay, double price) reservation in this.reservations) 
            {
                if(reservation.arrival == minDataHelp.GetArrival() 
                    && reservation.depature == minDataHelp.GetDepature() 
                    && reservation.numberOfGuest == minDataHelp.GetNumberOfGuest()) 
                {
                    reservations.Remove(reservation);
                    reservations.Sort();
                    break;
                }
            }
        }
        public string ShowReservation() 
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"Pokój numer {this.number} jest zajęty w datach:\n");
            foreach((DateTime arrival, DateTime depature, int numberOfGuest,
                bool ifPay, double price) reservation in this.reservations) 
            {
                if (reservation.ifPay)
                {
                    sb.Append($"{reservation.arrival} - {reservation.depature}," +
                        $" rezerwował gość numer {reservation.numberOfGuest}," +
                        $" została ona opłacona," +
                        $" cena wynosi {reservation.price}zł\n");
                }
                else
                {
                    sb.Append($"{reservation.arrival} - {reservation.depature}," +
                        $" rezerwował gość numer {reservation.numberOfGuest}," +
                        $" nie została ona opłacona," +
                        $" cena wynosi {reservation.price}zł\n");
                }
            }
            return sb.ToString();
        }
        public string ShowReservation(int numberOfGuest)
        {
            StringBuilder sb = new StringBuilder();
            foreach ((DateTime arrival, DateTime depature, int numberOfGuest,
                bool ifPay, double price) reservation in this.reservations)
            {
                if(reservation.numberOfGuest == numberOfGuest) 
                {
                    if (reservation.ifPay)
                    {
                        sb.Append($"{reservation.arrival} - {reservation.depature}," +
                            $" zarezerwonano pokój numer {this.number}," +
                            $" rezerwacja została opłacona," +
                            $" cena wynosi {reservation.price}zł\n");
                    }
                    else
                    {
                        sb.Append($"{reservation.arrival} - {reservation.depature}," +
                            $" zarezerwowano pokój numer {this.number}," +
                            $" rezerwacja nie została opłacona," +
                            $" cena wynosi {reservation.price}zł\n");
                    }
                }
            }
            return sb.ToString();
        }
        public bool IfReserved()
        {
            if (reservations.Count != 0) 
            {
                DateTime date1 = DateTime.Now;
                reservations.Sort();
                foreach((DateTime arrival, DateTime depature, int numberOfGuest, bool ifPay, double price) reservation in this.reservations) 
                {
                    if(DateTime.Compare(date1, reservation.arrival)>=0 && DateTime.Compare(date1, reservation.depature) <= 0) 
                    {
                        return true;
                    }
                }
                return false;
            }
            else 
            {
                return false;
            }
        }
        public bool IfReservedInTime(DateTime arrival, DateTime depature) 
        {
            if(reservations.Count != 0) 
            {
                reservations.Sort(); 
                foreach ((DateTime arrival, DateTime depature, int numberOfGuest,
                    bool ifPay, double price) reservation in this.reservations) 
                {
                    if(DateTime.Compare(arrival, reservation.arrival)<0 
                        && DateTime.Compare(depature, reservation.arrival) < 0) 
                    {
                        return false;
                    }
                    else if((DateTime.Compare(arrival, reservation.arrival) >= 0 
                        && DateTime.Compare(arrival, reservation.depature) <= 0) 
                        || (DateTime.Compare(depature, reservation.arrival) >= 0 
                        && DateTime.Compare(depature, reservation.depature) <= 0)) 
                    {
                        return true;
                    }
                }
                return false;
            }
            else 
            {
                return false;
            }
        }
        public (bool ifPay,double price) Payed(MinDataHelp minDataHelp, double accountBalance) 
        {
            foreach ((DateTime arrival, DateTime depature, int numberOfGuest,
                bool ifPay, double price) reservation in this.reservations)
            {
                if (reservation.arrival == minDataHelp.GetArrival() 
                    && reservation.depature == minDataHelp.GetDepature() 
                    && reservation.numberOfGuest == minDataHelp.GetNumberOfGuest())
                {
                    if(accountBalance >= reservation.price) 
                    {
                        (DateTime arrival, DateTime depature, int numberOfGuest,
                            bool ifPay, double price) newReservation = 
                            (reservation.arrival, reservation.depature,
                            reservation.numberOfGuest, true, reservation.price);
                        reservations.Remove(reservation);
                        reservations.Add(newReservation);
                        reservations.Sort();
                        return (true, reservation.price);
                    }
                    else 
                    {
                        return (false, 0);
                    }
                }
            }
            return (false, 0);
        }
        public void RemoveOldReservation() 
        {
            
            for(int i = reservations.Count-1; i>=0; i--) 
            {
                if (DateTime.Compare(reservations[i].depature, DateTime.Now) < 0)
                {
                    reservations.RemoveAt(i);
                    continue;
                }
                else if (DateTime.Compare(reservations[i].arrival, DateTime.Now) < 0
                    && !reservations[i].ifPay)
                {
                    reservations.RemoveAt(i);
                }
            }
        }
        public int HowManyOldReservation() 
        {
            int OldReservations = 0;
            foreach((DateTime arrival, DateTime depature, int numberOfGuest, 
                bool ifPay, double price) reservation in this.reservations) 
            {
                if(DateTime.Compare(reservation.depature,DateTime.Now) < 0) 
                {
                    OldReservations++;
                    continue;
                }
                else if(DateTime.Compare(reservation.arrival, DateTime.Now) < 0
                    && !reservation.ifPay) 
                {
                    OldReservations++;
                }
            }
            return OldReservations;
        }
        public bool Equals(Room room) 
        {
            if (this.number == room.number) 
            {
                if (this.howManyBeds == room.howManyBeds)
                {
                    bool same;
                    foreach((DateTime arrival, DateTime depature, int numberOfGuest,
                        bool ifPay, double price) reservation1 in reservations) 
                    {
                        same = false;
                        foreach ((DateTime arrival, DateTime depature, 
                            int numberOfGuest, bool ifPay, double price) 
                            reservation2 in reservations)
                        {
                            if(DateTime.Compare(reservation1.arrival, reservation2.arrival)==0
                                &&DateTime.Compare(reservation1.depature, reservation2.depature)==0
                                &&reservation1.numberOfGuest==reservation2.numberOfGuest
                                &&reservation1.ifPay==reservation2.ifPay
                                &&reservation1.price==reservation2.price) 
                            {
                                same = true;
                                break;
                            }
                        }
                        if(same == false) 
                        {
                            return false;
                        }
                    }
                    return true;
                }
            }
            return false;
        }
        public bool IfPay(MinDataHelp minDataHelp) 
        {
            foreach ((DateTime arrival, DateTime depature,
                            int numberOfGuest, bool ifPay, double price)
                            reservation in reservations)
            {
                if (reservation.arrival == minDataHelp.GetArrival() && reservation.depature == minDataHelp.GetDepature() && reservation.numberOfGuest == minDataHelp.GetNumberOfGuest()) 
                {
                    return reservation.ifPay;
                }
            }
            return false;
        }
    }
}
