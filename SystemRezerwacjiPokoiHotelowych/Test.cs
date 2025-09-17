using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiPokoiHotelowych
{
    class Test
    {
        public static void ShowResultTests(Hotel hotel) 
        {
            Console.Clear();
            TestResult(AddGuestTest(hotel),
                "Wynik testu dodawania gości: ");
            TestResult(AddReserveationTest(hotel),
                "Wynik testu dodawania rezerwacji: ");
            TestResult(HowManyFreeRoomTest(hotel),
                "Wynik testu sprawdzania ile jest wolnych pokoi: ");
            TestResult(LoadTest(hotel),
                "Wynik testu ładowania hotelu: ");
            TestResult(SaveTest(hotel),
                "Wynik testu zapisywania hotelu: ");
            TestResult(PayTest(hotel),
                "Wynik testu opłacenia rezerwacji: ");
            TestResult(RemoveOldTest(hotel),
                "Wynik testu usuniecia starych rezerwacji: ");
            TestResult(SetPriceForBedTest(hotel),
                "Wynik testu ustawienia ceny za łóżko w hotelu: ");
            TestResult(SetAccountBallanceTest(hotel),
                "Wynik testu ustawienia stanu konta hotelowego: ");
            TestResult(RemoveAllReservationsSameTimeSameGuestTest(hotel),
                "Wynik testu usuwania rezerwacji tego samego gościa na ten sam" +
                " czas w wszystkich pokojach: ");
            Tools.Pauze();
        }
        public static bool AddGuestTest(Hotel hotel) 
        {
            Hotel hotelTest = new Hotel(hotel);
            int amountOfGuestStart = hotelTest.guests.HowManyGuests();
            Guest guest1 = new Guest(hotelTest.guests.HowManyGuests() + 1,
                "J", "K");
            hotelTest.guests.AddNewGuest(guest1);
            Guest guest2 = new Guest(hotelTest.guests.HowManyGuests() + 1,
                "T", "G");
            hotelTest.guests.AddNewGuest(guest2);
            Guest guest3 = new Guest(hotelTest.guests.HowManyGuests() + 1,
                "A", "M");
            hotelTest.guests.AddNewGuest(guest3);
            return (amountOfGuestStart + 3) == hotelTest.guests.HowManyGuests();
        }
        public static bool AddReserveationTest(Hotel hotel) 
        {
            Hotel hotelTest = new Hotel(hotel);
            MinDataHelp minDataHelp = new MinDataHelp(ArrivalTimeForTest(hotelTest),
                DepatureTimeForTest(hotelTest), 1);
            for (int i=0; i<3; i++) 
            {
                hotelTest.rooms.AddReservation(i + 1, minDataHelp, 100);
            }
            return (hotelTest.HowManyRooms() - 3) == hotelTest.rooms.FreeRooms();
        }
        public static bool HowManyFreeRoomTest(Hotel hotel)
        {
            Hotel hotelTest = new Hotel(hotel);
            return hotelTest.HowManyRooms() == hotelTest.rooms.FreeRooms();
        }
        public static bool SaveTest(Hotel hotel)
        {
            Hotel hotelTest = new Hotel(hotel);
            Start.SaveHotel(hotelTest, $"{hotelTest.GetNormalHotelName()}test");
            Hotel hotelTest2 = Start.LoadHotel($"{hotelTest.GetNormalHotelName()}test");
            File.Delete($"{hotelTest.GetNormalHotelName()}test.xml");
            return hotelTest.Equals(hotelTest2);
        }
        public static bool LoadTest(Hotel hotel)
        {
            Hotel hotel1 = Start.LoadHotel(hotel.GetNormalHotelName());
            Hotel hotel2 = Start.LoadHotel(hotel.GetNormalHotelName());
            return hotel1.Equals(hotel2);
        }
        public static bool PayTest(Hotel hotel) 
        {
            Hotel hotelTest = new Hotel(hotel);
            MinDataHelp minDataHelp = new MinDataHelp(ArrivalTimeForTest(hotelTest),
                DepatureTimeForTest(hotelTest), 1);
            hotelTest.rooms.AddReservation(1, minDataHelp, 100);
            hotelTest.hotelFinances.AddAccountBalance(100);
            hotelTest.rooms.PayedReservation(1, minDataHelp, hotelTest.hotelFinances.GetAccountBalance());
            return hotelTest.rooms.ifPay(1, minDataHelp);
        }
        public static bool RemoveOldTest(Hotel hotel)
        {
            Hotel hotelTest = new Hotel(hotel);
            MinDataHelp minDataHelp = new MinDataHelp(ArrivalTimeForTest(hotelTest).AddDays(-5),
                DepatureTimeForTest(hotelTest).AddDays(-5), 1);
            hotelTest.rooms.AddReservation(1, minDataHelp, 100);
            hotelTest.rooms.AddReservation(2, minDataHelp, 100);
            hotelTest.rooms.AddReservation(3, minDataHelp, 100);
            
            MinDataHelp minDataHelp2 = new MinDataHelp(ArrivalTimeForTest(hotelTest),
                DepatureTimeForTest(hotelTest), 1);
            hotelTest.rooms.AddReservation(1, minDataHelp2, 100);
            hotelTest.rooms.AddReservation(2, minDataHelp2, 100);
            hotelTest.rooms.AddReservation(3, minDataHelp2, 100);
            
            if (hotelTest.rooms.HowManyOldReservation() == 6) 
            {
                hotelTest.rooms.RemoveOldReservation();
            }
            else 
            {
                return false;
            }
            return hotelTest.rooms.HowManyOldReservation() == 0;
        }
        public static bool SetPriceForBedTest(Hotel hotel)
        {
            Hotel hotelTest = new Hotel(hotel);
            double priceOld = hotelTest.hotelFinances.GetPriceForBed();
            Random random = new Random();
            double priceNew;
            while (true) 
            {
                priceNew = random.Next(1, 1000) + random.NextDouble();
                priceNew = Math.Round(priceNew, 2);
                if (priceNew != priceOld) 
                {
                    hotelTest.hotelFinances.SetPriceForBed(priceNew);
                    break;
                }
            }
            return priceOld != hotelTest.hotelFinances.GetPriceForBed() 
                && priceNew == hotelTest.hotelFinances.GetPriceForBed();
        }
        public static bool SetAccountBallanceTest(Hotel hotel)
        {
            Hotel hotelTest = new Hotel(hotel);
            double ballanceNow = hotelTest.hotelFinances.GetAccountBalance();
            Random random = new Random();
           
            double add = random.Next(1, 1000) + random.NextDouble();
            add = Math.Round(add, 2);
            hotelTest.hotelFinances.AddAccountBalance(add);
            
            double minus = random.Next(1, 1000) + random.NextDouble();
            minus *= -1;
            minus = Math.Round(minus, 2);
            hotelTest.hotelFinances.AddAccountBalance(minus);
            
            ballanceNow += (add + minus);
            return ballanceNow == hotelTest.hotelFinances.GetAccountBalance();
        }
        public static bool RemoveAllReservationsSameTimeSameGuestTest(Hotel hotel)
        {
            Hotel hotelTest = new Hotel(hotel);
            MinDataHelp minDataHelp = new MinDataHelp(ArrivalTimeForTest(hotelTest), DepatureTimeForTest(hotelTest), 1);
            for (int i = 0; i < 3; i++)
            {
                hotelTest.rooms.AddReservation(i + 1, minDataHelp, 100);
            }
            hotelTest.rooms.RemoveReservation(minDataHelp);
            return hotelTest.HowManyRooms() == hotelTest.rooms.FreeRooms();
        }
        private static DateTime ArrivalTimeForTest(Hotel hotel) 
        {
            DateTime arrival = new DateTime(DateTime.Today.Year, DateTime.Today.Month,
                DateTime.Today.Day, hotel.hotelhours.GetHotelDayStart(), 0, 0);
            return arrival.AddDays(-1);
        }
        private static DateTime DepatureTimeForTest(Hotel hotel)
        {
            DateTime depature = new DateTime(DateTime.Today.Year, DateTime.Today.Month,
                DateTime.Today.Day, hotel.hotelhours.GetHotelDayStart(), 0, 0);
            return depature.AddDays(1);
        }
        public static void TestResult(bool result, string text) 
        {
            Console.Write(text);
            if (result)
            {
                Console.Write("Poprawnie");
            }
            else
            {
                Console.Write("Błąd");
            }
            Console.Write("\n");
        }
    }
}
