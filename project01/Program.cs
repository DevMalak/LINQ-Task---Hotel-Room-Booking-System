namespace project01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Room> rooms = new List<Room>
            {
                new Room { Id = 1, RoomNumber = "101", Type = "Single", PricePerNight = 500, IsBooked = false, Floor = 1 },
                new Room { Id = 2, RoomNumber = "102", Type = "Double", PricePerNight = 800, IsBooked = true, Floor = 1 },
                new Room { Id = 3, RoomNumber = "201", Type = "Suite", PricePerNight = 1500, IsBooked = false, Floor = 2 },
                new Room { Id = 4, RoomNumber = "202", Type = "Single", PricePerNight = 550, IsBooked = true, Floor = 2 },
                new Room { Id = 5, RoomNumber = "301", Type = "Double", PricePerNight = 900, IsBooked = false, Floor = 3 },
                new Room { Id = 6, RoomNumber = "302", Type = "Suite", PricePerNight = 1700, IsBooked = true, Floor = 3 },
                new Room { Id = 7, RoomNumber = "401", Type = "Single", PricePerNight = 600, IsBooked = false, Floor = 4 },
                new Room { Id = 8, RoomNumber = "402", Type = "Double", PricePerNight = 950, IsBooked = false, Floor = 4 }
            };

            // Get all available rooms
            var availableRooms = rooms.Where(r => !r.IsBooked);

            Console.WriteLine("Available Rooms:");

            foreach (var room in availableRooms)
            {
                Console.WriteLine(room.RoomNumber);
            }

            // Display only room numbers
            var roomNumbers = rooms.Select(r => r.RoomNumber);

            Console.WriteLine("\nRoom Numbers:");

            foreach (var number in roomNumbers)
            {
                Console.WriteLine(number);
            }

            // Get first available suite room
            var firstSuite = rooms.FirstOrDefault(r => r.Type == "Suite" && !r.IsBooked);

            Console.WriteLine("\nFirst Available Suite:");

            if (firstSuite != null)
            {
                Console.WriteLine(firstSuite.RoomNumber);
            }

            // Sort rooms by price
            var sortedRooms = rooms.OrderBy(r => r.PricePerNight);

            Console.WriteLine("\nRooms Sorted By Price:");

            foreach (var room in sortedRooms)
            {
                Console.WriteLine($"{room.RoomNumber} - {room.PricePerNight}");
            }

            // Count booked rooms
            int bookedCount = rooms.Count(r => r.IsBooked);

            Console.WriteLine($"\nBooked Rooms Count: {bookedCount}");

            // Calculate average room price
            double averagePrice = rooms.Average(r => r.PricePerNight);

            Console.WriteLine($"\nAverage Price: {averagePrice}");

            // Get most expensive room
            var expensiveRoom = rooms.OrderByDescending(r => r.PricePerNight).First();

            Console.WriteLine("\nMost Expensive Room:");
            Console.WriteLine($"Room {expensiveRoom.RoomNumber} - {expensiveRoom.Type}");

            // - Rooms on Floor 2
            var floorRooms = rooms.Where(r => r.Floor == 2);

            Console.WriteLine("\nRooms On Floor 2:");

            foreach (var room in floorRooms)
            {
                Console.WriteLine(room.RoomNumber);
            }

            //  - Search by Type
            var singleRooms = rooms.Where(r => r.Type == "Single");

            Console.WriteLine("\nSingle Rooms:");

            foreach (var room in singleRooms)
            {
                Console.WriteLine(room.RoomNumber);
            }

            //  - Group By Type
            var groupedRooms = rooms.GroupBy(r => r.Type);

            Console.WriteLine("\nRooms Grouped By Type:");

            foreach (var group in groupedRooms)
            {
                Console.WriteLine($"\n{group.Key}");

                foreach (var room in group)
                {
                    Console.WriteLine(room.RoomNumber);
                }
            }

            //  - Available Rooms Sorted By Price
            var availableSorted = rooms
                .Where(r => !r.IsBooked)
                .OrderBy(r => r.PricePerNight);

            Console.WriteLine("\nAvailable Rooms Sorted By Price:");

            foreach (var room in availableSorted)
            {
                Console.WriteLine($"{room.RoomNumber} - {room.PricePerNight}");
            }

            //  - Cheapest Room
            var cheapestRoom = rooms.OrderBy(r => r.PricePerNight).First();

            Console.WriteLine("\nCheapest Room:");
            Console.WriteLine($"{cheapestRoom.RoomNumber} - {cheapestRoom.PricePerNight}");

            // - Price Greater Than 1000
            var expensiveRooms = rooms.Where(r => r.PricePerNight > 1000);

            Console.WriteLine("\nRooms Price Greater Than 1000:");

            foreach (var room in expensiveRooms)
            {
                Console.WriteLine($"{room.RoomNumber} - {room.PricePerNight}");
            }
        }
    }

    class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }
        public string Type { get; set; }
        public double PricePerNight { get; set; }
        public bool IsBooked { get; set; }
        public int Floor { get; set; }
    }
}
