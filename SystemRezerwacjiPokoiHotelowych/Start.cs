using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Runtime.Serialization;
using System.Xml;

namespace SystemRezerwacjiPokoiHotelowych
{
    class Start
    {
        public static Hotel Config() 
        {
            Hotel hotel;
            string hotelName = Start.GiveHotelName();
            if (File.Exists($"{hotelName}.xml"))
            {
                hotel = Start.LoadHotel(hotelName);
            }
            else
            {
                hotel = Start.CreateHotel(hotelName);
                Start.SaveHotel(hotel, hotel.GetNormalHotelName());
            }
            return hotel;
        }
        public static string GiveHotelName() 
        {
            Console.Write("Podaj nazwę hotelu: ");
            return Console.ReadLine();
        }
        public static Hotel LoadHotel(string hotelName) 
        {
            FileStream fs = new FileStream($"{hotelName}.xml", FileMode.Open);
            XmlDictionaryReader reader = XmlDictionaryReader.CreateTextReader(fs,
                new XmlDictionaryReaderQuotas());
            DataContractSerializer ser = new DataContractSerializer(typeof(Hotel));
            Hotel hotel = (Hotel)ser.ReadObject(reader, true);
            reader.Close();
            fs.Close();
            hotel.rooms.ToInput();
            return hotel;
        }
        public static void SaveHotel(Hotel hotel, string hotelName) 
        {
            hotel.rooms.ToOutput();
            FileStream writer = new FileStream($"{hotelName}.xml", FileMode.Create);
            DataContractSerializer ser =
                new DataContractSerializer(typeof(Hotel));
            ser.WriteObject(writer, hotel);
            writer.Close();
        }
        public static Hotel CreateHotel(string hotelName) 
        {
            while (true)
            {
                Console.Clear();
                try
                {
                    int hotelDayStart = Tools.GiveIntForRange(
                        "Podaj godzinę o której zaczyna się doba hotelowa:", 1, 24);
                    int hotelDayEnd = Tools.GiveIntForRange(
                        "Podaj godzinę o której kończy się doba hotelowa:", 1, 24);
                    if (hotelDayStart > hotelDayEnd)
                    {
                        int floors = Tools.GiveIntPlus(
                            "Podaj liczbę pięter hotelu:");
                        int roomsInFloor = Tools.GiveIntPlus(
                            "Podaj liczbę pokoi, która jest na każdym z pięter:");
                        double priceForBed = Tools.GiveDoublePlus(
                            "Podaj cene za łóżko za jedną noc:");
                        double accountBalance = Tools.GiveDoublePlus(
                            "Podaj stan konta bankowego hotelu:");
                        return new Hotel(hotelDayStart, hotelDayEnd, floors,
                            roomsInFloor, hotelName, priceForBed, accountBalance);
                    }
                    else 
                    {
                        Console.WriteLine("Koniec doby hotelowej musi być godziną" +
                            " wczesniejszą niż godzina rozpoczęcia doby hotelowej.");
                        Tools.Pauze();
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Tools.Pauze();
                }
            }
        }
    }
}
