using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace SystemRezerwacjiPokoiHotelowych
{
    [DataContract]
    class RoomsList
    {
        [DataMember]
        private Room[] outputRoom { get; set; }
        private Room[,] rooms { get; set; }
        [DataMember]
        private int roomsInFloor { get; set; }
        [DataMember]
        private int floors { get; set; }
        public RoomsList(int floors, int roomsInFloor) 
        {
            this.floors = floors;
            this.roomsInFloor = roomsInFloor;
            this.rooms = new Room[floors, roomsInFloor];
            this.outputRoom = new Room[floors * roomsInFloor];
            int bedsInRoom;
            int number = 1;
            for (int i = 0; i < floors; i++)
            {
                for (int j = 0; j < roomsInFloor; j++)
                {
                    while (true)
                    {
                        try 
                        {
                            Console.Clear();
                            bedsInRoom = 
                                Tools.GiveIntForRange($"Podaj ile osobowy jest " +
                                $"pokój nr {number}:", 1, 5);
                            break;
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                            Tools.Pauze();
                        }
                    }
                    rooms[i, j] = new Room(number, bedsInRoom);
                    number++;
                }
            }
        }
        public RoomsList(RoomsList roomsList)
        {
            this.floors = roomsList.floors;
            this.roomsInFloor = roomsList.roomsInFloor;
            this.rooms = new Room[floors, roomsInFloor];
            for (int i = 0; i < floors; i++)
            {
                for (int j = 0; j < roomsInFloor; j++)
                {
                    rooms[i, j] = new Room(roomsList.rooms[i,j].GetNumber(),
                        roomsList.rooms[i,j].GetHowManyBeds(), new List<(
                        DateTime arrival, DateTime depature, int numberOfGuest,
                        bool ifPay, double price)>());
                }
            }
        }
        public bool IfReserved(int row, int column) 
        {
            return this.rooms[row, column].IfReserved();
        }
        public bool IfReservedInTime(int row, int column,DateTime arrival, DateTime depature)
        {
            return this.rooms[row, column].IfReservedInTime(arrival,depature);
        }
        public void AddReservation(int numberOfRoom, MinDataHelp minDataHelp , double price)
        {
            int i = (numberOfRoom - 1) / this.roomsInFloor;
            int j = (numberOfRoom - 1) % this.roomsInFloor;
            this.rooms[i, j].AddReservation(minDataHelp, price);
        }
        public int FreeRooms()
        {
            int result = 0;
            for (int i = 0; i < this.floors; i++)
            {
                for (int j = 0; j < this.roomsInFloor; j++)
                {
                    if (!this.rooms[i, j].IfReserved())
                    {
                        result++;
                    }
                }
            }
            return result;
        }
        public int FreeRooms(DateTime arrival, DateTime depature)
        {
            int result = 0;
            for (int i = 0; i < this.floors; i++)
            {
                for (int j = 0; j < this.roomsInFloor; j++)
                {
                    if (!this.rooms[i, j].IfReservedInTime(arrival, depature))
                    {
                        result++;
                    }
                }
            }
            return result;
        }
        public void ShowFreeRooms(DateTime arrival, DateTime depature)
        {
            Console.WriteLine($"Wolne pokoje w terminie pomiędzy {arrival} a " +
                $"{depature} to:");
            foreach (Room room in this.rooms)
            {
                if (!room.IfReservedInTime(arrival, depature))
                {
                    Console.WriteLine($"Pokój numer {room.GetNumber()} - " +
                        $"{room.GetHowManyBeds()} ososbowy");
                }
            }
        }
        public string ShowReservationForRoom(int numberOfRoom)
        {
            int i = (numberOfRoom - 1) / this.roomsInFloor;
            int j = (numberOfRoom - 1) % this.roomsInFloor;
            return this.rooms[i, j].ShowReservation();
        }
        public string ShowReservationGuest(int numberOfGuest)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"Rezerwacje gościa {numberOfGuest}:\n");
            foreach (Room room in rooms) 
            {
                sb.Append(room.ShowReservation(numberOfGuest));
            }
            return sb.ToString();
        }
        public void RemoveReservation(MinDataHelp minDataHelp)
        {
            foreach(Room room in rooms) 
            {
                room.RemoveReservation(minDataHelp);
            }
        }
        public void RemoveReservation( int numberOfRoom, MinDataHelp minDataHelp)
        {
            int i = (numberOfRoom - 1) / this.roomsInFloor;
            int j = (numberOfRoom - 1) % this.roomsInFloor;
            this.rooms[i, j].RemoveReservation(minDataHelp);
        }
        public (double minus, string text) PayedReservation( int numberOfRoom, MinDataHelp minDataHelp , 
            double accountBalance)
        {
            int i = (numberOfRoom - 1) / this.roomsInFloor;
            int j = (numberOfRoom - 1) % this.roomsInFloor;
            (bool ifPay,double price) ifGood = this.rooms[i, j].Payed(minDataHelp, 
                accountBalance);
            if (ifGood.ifPay) 
            {
                return (ifGood.price, $"Pokój {numberOfRoom} opłacony");
            }
            else 
            {
                return (0, $"Błąd! Pokój {numberOfRoom} nie opłacony");
            }
        }
        public int[] GetArrayFreeRooms(DateTime arrival, DateTime depature)
        {
            int[] numbersOfRooms = new int[this.FreeRooms(arrival, depature)];
            int i = 0;
            foreach (Room room in this.rooms)
            {
                if (!room.IfReservedInTime(arrival, depature))
                {
                    numbersOfRooms[i] = room.GetNumber();
                    i++;
                }
            }
            return numbersOfRooms;
        }
        public int GetBedsInRoom(int numberOfRoom) 
        {
            int i = (numberOfRoom - 1) / this.roomsInFloor;
            int j = (numberOfRoom - 1) % this.roomsInFloor;
            return this.rooms[i, j].GetHowManyBeds();
        }
        public void RemoveOldReservation() 
        {
            foreach(Room room in rooms) 
            {
                room.RemoveOldReservation();
            }
        }
        public int HowManyOldReservation() 
        {
            int OldReservations = 0;
            foreach(Room room in rooms) 
            {
                OldReservations += room.HowManyOldReservation();
            }
            return OldReservations;
        }
        public bool Equals(RoomsList rooms) 
        {
            if(this.floors == rooms.floors) 
            {
                if(this.roomsInFloor == rooms.roomsInFloor) 
                {
                    foreach(Room room in this.rooms) 
                    {
                        int i = (room.GetNumber() - 1) / this.roomsInFloor;
                        int j = (room.GetNumber() - 1) % this.roomsInFloor;
                        if (!room.Equals(rooms.rooms[i, j])) 
                        {
                            return false;
                        }
                    }
                    return true;
                }
            }
            return false;
        }
        public int GetFloors() 
        {
            return this.floors;
        }
        public int GetRoomsInFloor() 
        {
            return this.roomsInFloor;
        }
        public void ToOutput() 
        {
            int outputIndex = 0;
            this.outputRoom = new Room[this.floors * this.roomsInFloor];
            for ( int i = 0; i < this.floors; i++) 
            {
                for (int j = 0; j < this.roomsInFloor; j++)
                {
                    this.outputRoom[outputIndex] = this.rooms[i, j];
                    outputIndex++;
                }
            }
        }
        public void ToInput() 
        {
            int outputIndex = 0;
            this.rooms = new Room[floors, roomsInFloor];
            for (int i = 0; i < this.floors; i++)
            {
                for (int j = 0; j < this.roomsInFloor; j++)
                {
                    this.rooms[i, j] = this.outputRoom[outputIndex];
                    outputIndex++;
                }
            }
        }
        public bool ifPay(int numberOfRoom, MinDataHelp minDataHelp) 
        {
            int i = (numberOfRoom - 1) / this.roomsInFloor;
            int j = (numberOfRoom - 1) % this.roomsInFloor;
            return rooms[i, j].IfPay(minDataHelp);
        }
    }
}
