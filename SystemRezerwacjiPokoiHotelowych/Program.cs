using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace SystemRezerwacjiPokoiHotelowych
{
    class Program
    {
        static void Main(string[] args)
        {
            Hotel hotel = Start.Config();
            Menu menu = new Menu(hotel);
            menu.MainMenu();
        } 
    }
}