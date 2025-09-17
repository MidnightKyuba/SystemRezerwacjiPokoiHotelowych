using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiPokoiHotelowych
{
    class Tools
    {
        public static void Pauze()
        {
            Console.WriteLine("Proszę naicsnąć przycisk by kontynuować...");
            Console.ReadKey();
        }
        public static int GiveIntPlus(string text)
        {
            Console.Write(text + " ");
            if (int.TryParse(Console.ReadLine(), out int result))
            {
                if (result >= 0)
                {
                    return result;
                }
                else
                {
                    return result * (-1);
                }
            }
            else
            {
                throw new Exception("Wartość powinna być liczbą całkowitą");
            }
        }
        public static int GiveIntForRange(string text, int min, int max)
        {
            Console.Write(text + " ");
            if (int.TryParse(Console.ReadLine(), out int result) && result <= max && result >= min)
            {
                return result;
            }
            else
            {
                throw new Exception($"Wartość powinna być liczbą całkowitą pomiędzy {min} a {max}");
            }
        }
        public static DateTime GiveDate(string text)
        {
            DateTime result;
            int year = DateTime.Today.Year;
            int month = DateTime.Today.Month;
            int day = DateTime.Today.Day;
            try
            {
                Console.Clear();
                year = GiveIntForRange($"Podaj rok {text}:", DateTime.Today.Year, DateTime.Today.Year + 3);
                month = GiveIntForRange($"Podaj miesiąc {text}:", 1, 12);
                if (month == 2 && year % 4 == 0)
                {
                    day = GiveIntForRange($"Podaj dzień {text}: ", 1, 29);
                }
                else if (month == 2 && year % 4 != 0)
                {
                    day = GiveIntForRange($"Podaj dzień {text}: ", 1, 28);
                }
                else if (month % 2 == 1 && month <= 7)
                {
                    day = GiveIntForRange($"Podaj dzień {text}: ", 1, 31);
                }
                else if (month % 2 == 0 && month <= 7)
                {
                    day = GiveIntForRange($"Podaj dzień {text}: ", 1, 30);
                }
                else if (month % 2 == 1 && month > 7)
                {
                    day = GiveIntForRange($"Podaj dzień {text}: ", 1, 30);
                }
                else
                {
                    day = GiveIntForRange($"Podaj dzień {text}: ", 1, 31);
                }
            }
            catch (Exception e)
            {
                Console.Clear();
                Console.WriteLine(e.Message);
                Pauze();
                throw new Exception("Błąd podania danych");
            }
            result = new DateTime(year, month, day);
            return result;
        }
        public static int GiveIntFromArray(int[] array)
        {
            if (int.TryParse(Console.ReadLine(), out int result))
            {
                foreach (int number in array)
                {
                    if (number == result)
                    {
                        return result;
                    }
                }
                throw new Exception($"Wybrano wartość która nie należy do zbioru");
            }
            else
            {
                throw new Exception($"Wartość powinna być liczbą całkowitą");
            }
        }
        public static (DateTime arrival, DateTime depature) GiveDateArrivalAndDepature(int hotelDayStart, int hotelDayEnd)
        {
            try
            {
                DateTime arrival = GiveDate("przyjazdu");
                DateTime depature = GiveDate("wyjazdu");
                arrival = new DateTime(arrival.Year, arrival.Month, arrival.Day, hotelDayStart, 0, 0);
                depature = new DateTime(depature.Year, depature.Month, depature.Day, hotelDayEnd, 0, 0);
                return (arrival, depature);
            }
            catch (Exception)
            {
                throw new Exception("Źle podane daty");
            }
        }
        public static double GiveDoublePlus(string text)
        {
            while (true)
            {
                Console.Clear();
                Console.Write(text + " ");
                if (double.TryParse(Console.ReadLine(), out double result))
                {
                    if (result >= 0)
                    {
                        return result;
                    }
                    else
                    {
                        result *= (-1);
                        return result;
                    }
                }
                else
                {
                    Console.WriteLine("Wartość musi być liczbą rzeczywistą");
                    Pauze();
                }
            }
        }
    }
}
