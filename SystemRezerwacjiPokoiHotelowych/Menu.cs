using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiPokoiHotelowych
{
    class Menu : MenuFunction
    {
        public Menu(Hotel hotel) : base(hotel)
        {
        }
        public void MainMenu()
        {
            bool running = true;
            int akcja;
            while (running)
            {
                this.ShowMenu();
                try
                {
                    akcja = Tools.GiveIntForRange("Podaj numer akcji, którą " +
                        "chcesz wykonać:", 1, 6);
                    switch (akcja)
                    {
                        case 1:
                            ReservationMenu();
                            break;
                        case 2:
                            GuestMenu();
                            break;
                        case 3:
                            FreeRoomsMenu();
                            break;
                        case 4:
                            FinancesMenu();
                            break;
                        case 5:
                            running = false;
                            Start.SaveHotel(base.hotel, base.hotel.GetNormalHotelName());
                            break;
                        case 6:
                            base.RunTest();
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Tools.Pauze();
                }
            }
        }
        private void ReservationMenu()
        {
            bool running = true;
            int akcja;
            while (running)
            {
                this.ShowMenuReservation();
                try
                {
                    akcja = Tools.GiveIntForRange("Podaj numer akcji, którą " +
                        "chcesz wykonać:", 1, 7);
                    switch (akcja)
                    {
                        case 1:
                            base.AddReservations();
                            break;
                        case 2:
                            base.hotel.rooms.RemoveOldReservation();
                            break;
                        case 3:
                            base.ShowReservationForRoom();
                            break;
                        case 4:
                            base.ShowReservationForGuest();
                            break;
                        case 5:
                            base.RemoveReservationForAllRoom();
                            break;
                        case 6:
                            base.RemoveReservationForOneRoom();
                            break;
                        case 7:
                            running = false;
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Tools.Pauze();
                }
            }
        }
        private void GuestMenu()
        {
            bool running = true;
            int akcja;
            while (running)
            {
                this.ShowMenuGuest();
                try
                {
                    akcja = Tools.GiveIntForRange("Podaj numer akcji, którą " +
                        "chcesz wykonać:", 1, 5);
                    switch (akcja)
                    {
                        case 1:
                            base.AddGuest();
                            break;
                        case 2:
                            base.ShowTheGuest();
                            break;
                        case 3:
                            base.ChangeToVIP();
                            break;
                        case 4:
                            base.ChangeGuestSurname();
                            break;
                        case 5:
                            running = false;
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Tools.Pauze();
                }
            }
        }
        private void FreeRoomsMenu()
        {
            bool running = true;
            int akcja;
            while (running)
            {
                this.ShowMenuFreeRooms();
                try
                {
                    akcja = Tools.GiveIntForRange("Podaj numer akcji, którą " +
                        "chcesz wykonać:", 1, 5);
                    switch (akcja)
                    {
                        case 1:
                            base.HowManyFreeRooms();
                            break;
                        case 2:
                            base.HowManyFreeRoomsInTime();
                            break;
                        case 3:
                            base.ShowState();
                            break;
                        case 4:
                            base.ShowStateInTime();
                            break;
                        case 5:
                            running = false;
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Tools.Pauze();
                }
            }
        }
        private void FinancesMenu()
        {
            bool running = true;
            int akcja;
            while (running)
            {
                this.ShowMenuFinances();
                try
                {
                    akcja = Tools.GiveIntForRange("Podaj numer akcji, którą " +
                        "chcesz wykonać:", 1, 6);
                    switch (akcja)
                    {
                        case 1:
                            base.PayForRooms();
                            break;
                        case 2:
                            base.AddMoneyToAccount();
                            break;
                        case 3:
                            base.ShowAccountBalance();
                            break;
                        case 4:
                            base.SetPriceForBed();
                            break;
                        case 5:
                            base.ShowPriceForBed();
                            break;
                        case 6:
                            running = false;
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Tools.Pauze();
                }
            }
        }
        private void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("MainMenu:");
            Console.WriteLine("1.Menu Rezerwacji");
            Console.WriteLine("2.Menu Gości");
            Console.WriteLine("3.Menu Wolnych Pokoi");
            Console.WriteLine("4.Menu Finansów");
            Console.WriteLine("5.Zakończ");
            Console.WriteLine("6.RunTest");
        }
        private void ShowMenuReservation() 
        {
            Console.Clear();
            Console.WriteLine("Menu Rezerwacji:");
            Console.WriteLine("1.Zarezerwuj pokoje");
            Console.WriteLine("2.Usuń stare rezerwacje");
            Console.WriteLine("3.Pokaz rezerwacje dla danego pokoju");
            Console.WriteLine("4.Pokaz rezerwacje danego gościa");
            Console.WriteLine("5.Usunięcie rezerwacji po numerze gościa i czasie pobytu " +
                "- wszystkie zarezerwowane pokoje");
            Console.WriteLine("6.Usunięcie rezerwacji po numerze gościa i czasie pobytu " +
                "- kąkretny zarezerwowany pokój");
            Console.WriteLine("7.Wróć");
        }
        private void ShowMenuGuest() 
        {
            Console.Clear();
            Console.WriteLine("Menu Gości:");
            Console.WriteLine("1.Dodaj nowego gościa");
            Console.WriteLine("2.Wyszukiwanie danych gościa");
            Console.WriteLine("3.Zmiana gościa na gościa VIP " +
                "lub zmiana klasy VIP gościa");
            Console.WriteLine("4.Zmiana nazwiska gościa");
            Console.WriteLine("5.Wróć");
        }
        private void ShowMenuFreeRooms() 
        {
            Console.Clear();
            Console.WriteLine("Menu Wolnych Pokoi:");
            Console.WriteLine("1.Ile wolnych pokoi - teraz");
            Console.WriteLine("2.Ile wolnych pokoi - w danym terminie");
            Console.WriteLine("3.Pokaz plan");
            Console.WriteLine("4.Pokaz wolne pokoje w danym terminie");
            Console.WriteLine("5.Wróć");
        }
        private void ShowMenuFinances() 
        {
            Console.Clear();
            Console.WriteLine("Menu Finansów:");
            Console.WriteLine("1.Zaznacz jako opłacone");
            Console.WriteLine("2.Dodaj wpłate na konto hotelu");
            Console.WriteLine("3.Pokaz stan konta hotelu");
            Console.WriteLine("4.Ustaw cene za łóżko za jeden dzień");
            Console.WriteLine("5.Pokaz cene za łóżko za jeden dzień");
            Console.WriteLine("6.Wróć");
        }
    }
}
