using System;
using MySql.Data.MySqlClient;

// Database Connection Class
class Database
{
    private string connectionString = "server=localhost;user=root;password=;database=bus_system";

    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(connectionString);
    }
}

// Model Class
class Booking
{
    public int BusId { get; set; }
    public string BusName { get; set; }
    public string PassengerName { get; set; }
    public int SeatNumber { get; set; }
}

// Repository Class (Database কাজ)
class BookingRepository
{
    private Database db = new Database();

    // Show Bus List
    public void ShowBuses()
    {
        using (var conn = db.GetConnection())
        {
            conn.Open();

            string query = "SELECT * FROM buses";
            MySqlCommand cmd = new MySqlCommand(query, conn);

            var reader = cmd.ExecuteReader();

            Console.WriteLine("\nAvailable Buses:");
            while (reader.Read())
            {
                Console.WriteLine($"ID: {reader["id"]} | Name: {reader["bus_name"]} | Seats: {reader["total_seat"]}");
            }
        }
    }

    // Get Bus Name (auto)
    public string GetBusName(int busId)
    {
        using (var conn = db.GetConnection())
        {
            conn.Open();

            string query = "SELECT bus_name FROM buses WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", busId);

            var result = cmd.ExecuteScalar();

            if (result == null)
                return null;

            return result.ToString();
        }
    }

    // Check Seat Availability
    public bool IsSeatAvailable(int busId, int seatNumber)
    {
        using (var conn = db.GetConnection())
        {
            conn.Open();

            string query = "SELECT COUNT(*) FROM bookings WHERE bus_id=@busId AND seat_number=@seat";
            MySqlCommand cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@busId", busId);
            cmd.Parameters.AddWithValue("@seat", seatNumber);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            return count == 0;
        }
    }

    // Add Booking
    public void AddBooking(Booking booking)
    {
        using (var conn = db.GetConnection())
        {
            conn.Open();

            string query = "INSERT INTO bookings (bus_id, bus_name, passenger_name, seat_number) VALUES (@busId, @busName, @name, @seat)";
            
            MySqlCommand cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@busId", booking.BusId);
            cmd.Parameters.AddWithValue("@busName", booking.BusName);
            cmd.Parameters.AddWithValue("@name", booking.PassengerName);
            cmd.Parameters.AddWithValue("@seat", booking.SeatNumber);

            cmd.ExecuteNonQuery();
        }
    }
}

// Service Layer (Logic)
class BookingService
{
    private BookingRepository repo = new BookingRepository();

    public void ShowBuses()
    {
        repo.ShowBuses();
    }

    public void BookSeat()
    {
        Console.Write("Enter Bus ID: ");
        int busId = int.Parse(Console.ReadLine());

        // Bus name auto fetch
        string busName = repo.GetBusName(busId);

        if (busName == null)
        {
            Console.WriteLine("❌ Invalid Bus ID!");
            return;
        }

        Console.Write("Enter Seat Number: ");
        int seat = int.Parse(Console.ReadLine());

        // Seat check
        if (!repo.IsSeatAvailable(busId, seat))
        {
            Console.WriteLine("❌ Seat already booked!");
            return;
        }

        Console.Write("Enter Your Name: ");
        string name = Console.ReadLine();

        Booking booking = new Booking
        {
            BusId = busId,
            BusName = busName,
            PassengerName = name,
            SeatNumber = seat
        };

        repo.AddBooking(booking);

        Console.WriteLine($"✅ Booking Confirmed for {busName}");
    }
}

// Main Program (UI)
class Program
{
    static void Main()
    {
        BookingService service = new BookingService();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("====== BUS TICKET SYSTEM ======");
            Console.WriteLine("1. Show Buses");
            Console.WriteLine("2. Book Ticket");
            Console.WriteLine("3. Exit");

            Console.Write("Choose: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    service.ShowBuses();
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                    break;

                case 2:
                    service.BookSeat();
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                    break;

                case 3:
                    return;

                default:
                    Console.WriteLine("❌ Invalid Choice!");
                    Console.ReadLine();
                    break;
            }
        }
    }
}