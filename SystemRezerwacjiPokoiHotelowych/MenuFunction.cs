using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiPokoiHotelowych
{
    class MenuFunction
    {
        protected Hotel hotel { get; set; }
        public MenuFunction(Hotel hotel) 
        {
            this.hotel = hotel;
        }
        public void AddReservations()
        {
            if (this.hotel.guests.HowManyGuests() != 0)
            {
                (DateTime arrival, DateTime depature) dateTup;
                try
                {
                    dateTup = Tools.GiveDateArrivalAndDepature(
                        this.hotel.hotelhours.GetHotelDayStart(), 
                        this.hotel.hotelhours.GetHotelDayEnd());
                    if (DateTime.Compare(dateTup.arrival, dateTup.depature) < 0)
                    {
                        Console.Clear();
                        int numberOfGuest = Tools.GiveIntForRange("Podaj numer gościa:", 
                            1, this.hotel.guests.HowManyGuests());
                        
                        Console.Clear();
                        this.hotel.rooms.ShowFreeRooms(dateTup.arrival, dateTup.depature);
                        Console.WriteLine("Liczba wolnych pokoi: {0}", this.hotel.rooms.FreeRooms(
                            dateTup.arrival, dateTup.depature));
                        int howMany = Tools.GiveIntForRange("Podaj ile pokoi chesz zarezerwować:",
                            1, this.hotel.rooms.FreeRooms(dateTup.arrival, dateTup.depature));
                        
                        for (int i = 0; i < howMany; i++)
                        {
                            Console.Clear();

                            this.hotel.rooms.ShowFreeRooms(dateTup.arrival, dateTup.depature);
                            int[] numbersOfRooms = new int[this.hotel.rooms.FreeRooms(
                                dateTup.arrival, dateTup.depature)];
                            numbersOfRooms = this.hotel.rooms.GetArrayFreeRooms(dateTup.arrival, dateTup.depature);
                            Console.WriteLine("Liczba wolnych pokoi: {0}", 
                                this.hotel.rooms.FreeRooms(dateTup.arrival, 
                                dateTup.depature));
                            
                            Console.Write("Podaj numer pokoiu chesz zarezerwować: ");
                            int numberOfRoom = Tools.GiveIntFromArray(numbersOfRooms);
                            
                            TimeSpan iledni = dateTup.depature - dateTup.arrival;
                            Guest guest = this.hotel.guests.FindGuest(numberOfGuest);
                            double price = guest.TotalPrice(this.hotel.rooms.GetBedsInRoom(numberOfRoom),
                                this.hotel.hotelFinances.GetPriceForBed() * iledni.Days);

                            MinDataHelp minDataHelp = new MinDataHelp(dateTup.arrival,
                                dateTup.depature, numberOfGuest);
                            this.hotel.rooms.AddReservation(numberOfRoom, minDataHelp, price);
                            Console.WriteLine($"Cena rezerwacji pokoju numer " +
                                $"{numberOfRoom} w dniach {dateTup.arrival} do " +
                                $"{dateTup.depature} wynosi {price} zł");
                            Tools.Pauze();
                        }
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Data przyjazdu musi być wcześniejsza od daty wyjazdu");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Tools.Pauze();
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Żeby dodać rezerwacje musisz dodać gościa");
                Tools.Pauze();
            }
        }
        public void AddGuest()
        {
            Console.Clear();
            Console.Write("Podaj imie gościa: ");
            string name = Console.ReadLine();
            Console.Write("\nPodaj nazwisko gościa: ");
            string surname = Console.ReadLine();
            Guest guest = new Guest(this.hotel.guests.HowManyGuests() + 1,
                name, surname);
            this.hotel.guests.AddNewGuest(guest);
        }
        public void HowManyFreeRooms() 
        {
            Console.WriteLine("Liczba obecnie wolnych pokoi: {0}", 
                this.hotel.rooms.FreeRooms());
            Tools.Pauze();
        }
        public void HowManyFreeRoomsInTime() 
        {
            try
            {
                (DateTime arrival, DateTime depature) dateTup = 
                    Tools.GiveDateArrivalAndDepature(this.hotel.hotelhours.GetHotelDayStart(),
                    this.hotel.hotelhours.GetHotelDayEnd());
                if (DateTime.Compare(dateTup.arrival, dateTup.depature) < 0)
                {
                    Console.WriteLine("Liczba wolnych pokoi od {0} do {1}: {2}",
                        dateTup.arrival,dateTup.depature, 
                        this.hotel.rooms.FreeRooms(dateTup.arrival, dateTup.depature));
                    Tools.Pauze();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Data przyjazdu musi być wcześniejsza od daty wyjazdu");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Tools.Pauze();
            }
        }
        public void ShowState()
        {
            Console.Clear();
            Console.WriteLine(this.hotel.ToString());
            Tools.Pauze();
        }
        public void ShowStateInTime()
        {
            try
            {
                (DateTime arrival, DateTime depature) dateTup = 
                    Tools.GiveDateArrivalAndDepature(this.hotel.hotelhours.GetHotelDayStart(),
                    this.hotel.hotelhours.GetHotelDayEnd());
                if (DateTime.Compare(dateTup.arrival, dateTup.depature) < 0)
                {
                    Console.Clear();
                    Console.WriteLine(this.hotel.ToString(dateTup.arrival, 
                        dateTup.depature));
                }
                else 
                {
                    Console.WriteLine("Data przyjazdu musi być wczesniejsza do daty wyjazdu");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Tools.Pauze();
        }
        public void PayForRooms() 
        {
            if (this.hotel.guests.HowManyGuests() != 0)
            {
                try
                {
                    Console.Clear();
                    int numberOfGuest = Tools.GiveIntForRange("Podaj numer gościa, " +
                        "którego rezerwacja została opłacona:", 1, this.hotel.guests.HowManyGuests());
                    (DateTime arrival, DateTime depature) dateTup = 
                        Tools.GiveDateArrivalAndDepature(this.hotel.hotelhours.GetHotelDayStart(), 
                        this.hotel.hotelhours.GetHotelDayEnd());
                    int numberOfRoom = Tools.GiveIntForRange("Podaj numer pokoju," +
                        " którego rezerwacje została opłacona:", 1, this.hotel.HowManyRooms());
                    if (DateTime.Compare(dateTup.arrival, dateTup.depature) < 0)
                    {
                        MinDataHelp minDataHelp = new MinDataHelp(dateTup.arrival, 
                            dateTup.depature, numberOfGuest);
                        (double price,string text) = this.hotel.rooms.PayedReservation(numberOfRoom,
                            minDataHelp, this.hotel.hotelFinances.GetAccountBalance());
                        this.hotel.hotelFinances.AddAccountBalance(price * (-1));
                        Console.WriteLine(text);
                    }
                    else
                    {
                        Console.WriteLine("Data przyjazdu musi być wcześniejsza " +
                            "niż data wyjazdu");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                Tools.Pauze();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Żeby dodać rezerwacje musisz dodać gościa");
                Tools.Pauze();
            }
        }
        public void ShowReservationForRoom() 
        {
            try 
            {
                Console.Clear();
                int numberOfRoom = Tools.GiveIntForRange("Podaj numer pokoju, którego" +
                    " rezerwacje chcesz sprawdzić:",1,this.hotel.HowManyRooms());
                Console.WriteLine(this.hotel.rooms.ShowReservationForRoom(numberOfRoom));
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Tools.Pauze();
        }
        public void ShowReservationForGuest() 
        {
            if (this.hotel.guests.HowManyGuests() != 0)
            {
                try
                {
                    Console.Clear();
                    int numberOfGuest = Tools.GiveIntForRange("Podaj numer gościa:", 
                        1, this.hotel.guests.HowManyGuests());
                    Console.WriteLine(this.hotel.rooms.ShowReservationGuest(numberOfGuest));
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                Tools.Pauze();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Żeby dodać rezerwacje musisz dodać gościa");
                Tools.Pauze();
            }
        }
        public void RemoveReservationForAllRoom() 
        {
            if (this.hotel.guests.HowManyGuests() != 0)
            {
                try
                {
                    Console.Clear();
                    int numberOfGuest = Tools.GiveIntForRange("Podaj numer gościa:", 1, 
                        this.hotel.guests.HowManyGuests());
                    (DateTime arrival, DateTime depature) dateTup = 
                        Tools.GiveDateArrivalAndDepature(this.hotel.hotelhours.GetHotelDayStart(),
                        this.hotel.hotelhours.GetHotelDayEnd());
                    if (DateTime.Compare(dateTup.arrival, dateTup.depature) < 0)
                    {
                        MinDataHelp minDataHelp = new MinDataHelp(dateTup.arrival, dateTup.depature, numberOfGuest);
                        this.hotel.rooms.RemoveReservation(minDataHelp);
                    }
                    else
                    {
                        Console.WriteLine("Data przyjazdu musi być wczesniejsza do daty wyjazdu");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Tools.Pauze();
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Żeby dodać rezerwacje musisz dodać gościa");
                Tools.Pauze();
            }
        }
        public void RemoveReservationForOneRoom() 
        {
            if (this.hotel.guests.HowManyGuests() != 0)
            {
                try
                {
                    Console.Clear();
                    int numberOfGuest = Tools.GiveIntForRange("Podaj numer gościa:", 1, 
                        this.hotel.guests.HowManyGuests());
                    int numberOfRoom = Tools.GiveIntForRange("Podaj numer pokoju, którego" +
                        " rezerwacje chcesz usunąć:", 1, this.hotel.HowManyRooms());
                    (DateTime arrival, DateTime depature) dateTup = 
                        Tools.GiveDateArrivalAndDepature(hotel.hotelhours.GetHotelDayStart(),
                        this.hotel.hotelhours.GetHotelDayEnd());
                    if (DateTime.Compare(dateTup.arrival, dateTup.depature) < 0)
                    {
                        MinDataHelp minDataHelp = new MinDataHelp(dateTup.arrival, 
                            dateTup.depature, numberOfGuest);
                        this.hotel.rooms.RemoveReservation( numberOfRoom,minDataHelp);
                    }
                    else
                    {
                        Console.WriteLine("Data przyjazdu musi być wczesniejsza " +
                            "do daty wyjazdu");
                        Tools.Pauze();
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Tools.Pauze();
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Żeby dodać rezerwacje musisz dodać gościa");
                Tools.Pauze();
            }
        }
        public void ShowTheGuest() 
        {
            if (this.hotel.guests.HowManyGuests() != 0)
            {
                try
                {
                    Console.Clear();
                    int numberOfGuest = Tools.GiveIntForRange("Podaj numer gościa:"
                        , 1, this.hotel.guests.HowManyGuests());
                    this.hotel.guests.ShowGuest(numberOfGuest);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                Tools.Pauze();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Żeby dodać rezerwacje musisz dodać gościa");
                Tools.Pauze();
            }
        }
        public void ChangeToVIP()
        {
            if (this.hotel.guests.HowManyGuests() != 0)
            {
                try
                {
                    Console.Clear();
                    int numberOfGuest = Tools.GiveIntForRange("Podaj numer gościa:",
                        1, this.hotel.guests.HowManyGuests());
                    int numberOfClass = Tools.GiveIntForRange("\n1.Silver\n2.Gold" +
                        "\n3.Platinum\n4.Diamond\nPodaj numer klasy VIP jaką " +
                        "chcesz przypisać gościowi:", 1, 4);
                    switch (numberOfClass)
                    {
                        case 1:
                            this.hotel.guests.ChangeToVIP(numberOfGuest,
                                VIPClass.Silver);
                            break;
                        case 2:
                            this.hotel.guests.ChangeToVIP(numberOfGuest,
                                VIPClass.Gold);
                            break;
                        case 3:
                            this.hotel.guests.ChangeToVIP(numberOfGuest,
                                VIPClass.Platinum);
                            break;
                        case 4:
                            this.hotel.guests.ChangeToVIP(numberOfGuest,
                                VIPClass.Diamond);
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Tools.Pauze();
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Żeby dodać rezerwacje musisz dodać gościa");
                Tools.Pauze();
            }
        }
        public void AddMoneyToAccount() 
        {
            Console.Clear();
            double money = Tools.GiveDoublePlus("Podaj ile pieniędzy zostało wpłacone:");
            this.hotel.hotelFinances.AddAccountBalance(money);
        }
        public void ShowAccountBalance() 
        {
            Console.Clear();
            Console.WriteLine($"Stan konta hotelu na ten moment to: " +
                $"{this.hotel.hotelFinances.GetAccountBalance()} zł");
            Tools.Pauze();
        }
        public void SetPriceForBed() 
        {
            Console.Clear();
            double price = Tools.GiveDoublePlus("Podaj ile ma kosztować jedno " +
                "łóżko na jeden dzień:");
            this.hotel.hotelFinances.SetPriceForBed(price);
        }
        public void ShowPriceForBed() 
        {
            Console.Clear();
            Console.WriteLine($"Cena za łożko za jeden dzień to: " +
                $"{this.hotel.hotelFinances.GetPriceForBed()} zł");
            Tools.Pauze();
        }
        public void ChangeGuestSurname() 
        {
            if (this.hotel.guests.HowManyGuests() != 0)
            {
                try
                {
                    Console.Clear();
                    Console.Write("Podaj nowe nazwisko gościa: ");
                    string newSurname = Console.ReadLine();
                    int numberOfGuest = Tools.GiveIntForRange("Podaj numer gościa:", 
                        1, this.hotel.guests.HowManyGuests());
                    this.hotel.guests.ChangeSurname(newSurname, numberOfGuest);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Tools.Pauze();
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Żeby dodać rezerwacje musisz dodać gościa");
                Tools.Pauze();
            }
        }
        public void RunTest() 
        {
            Test.ShowResultTests(hotel);
        }
    }
}
