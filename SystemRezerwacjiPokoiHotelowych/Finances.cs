using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace SystemRezerwacjiPokoiHotelowych
{
    [DataContract]
    class Finances
    {
        [DataMember]
        private double accountBalance { get; set; }
        [DataMember]
        private double priceForBed { get; set; }
        public Finances(double accountBalance, double priceForBed) 
        {
            this.accountBalance = accountBalance;
            this.priceForBed = priceForBed;
        }
        public double GetAccountBalance()
        {
            return this.accountBalance;
        }
        public void AddAccountBalance(double accountBalance)
        {
            this.accountBalance += Math.Round(accountBalance, 2);
        }
        public double GetPriceForBed()
        {
            return this.priceForBed;
        }
        public void SetPriceForBed(double priceForBed)
        {
            this.priceForBed = Math.Round(priceForBed, 2);
        }
        public bool Equals(Finances finances) 
        {
            return this.accountBalance == finances.accountBalance 
                && this.priceForBed == finances.priceForBed;
        }
    }
}
