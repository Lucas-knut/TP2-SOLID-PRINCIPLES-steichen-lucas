namespace HotelReservation.Services;

using HotelReservation.Models;
using HotelReservation.Repositories;

public class ReservationService
{
    private readonly IReservationRepository _reservationRepo;
    private readonly ReservationDomainService _domainService;
    private static int _counter = 0;

    private static readonly List<Room> _rooms = new()
    {
        new Room { Id = "101", Type = "Standard", MaxGuests = 2, PricePerNight = 80m },
        new Room { Id = "102", Type = "Standard", MaxGuests = 2, PricePerNight = 80m },
        new Room { Id = "201", Type = "Suite", MaxGuests = 2, PricePerNight = 200m },
        new Room { Id = "301", Type = "Family", MaxGuests = 4, PricePerNight = 120m }
    };

    public ReservationService()
    {
        _reservationRepo = new InMemoryReservationRepository();
        _domainService = new ReservationDomainService();
    }

    public string CreateReservation(string guestName, string roomId, DateTime checkIn,
        DateTime checkOut, int guestCount, string roomType, string email)
    {
        Console.WriteLine($"[LOG] Creating reservation for {guestName}...");

        var room = _rooms.FirstOrDefault(r => r.Id == roomId);
        if (room == null)
            throw new Exception($"Room {roomId} not found");

        _domainService.ValidateCapacity(room, guestCount);
        _domainService.ValidateAvailability(roomId, checkIn, checkOut, _reservationRepo.GetAll());

        var nights = (checkOut - checkIn).Days;
        var total = nights * room.PricePerNight;

        _counter++;
        var reservation = new Reservation
        {
            Id = $"R-{_counter:D3}",
            GuestName = guestName,
            RoomId = roomId,
            CheckIn = checkIn,
            CheckOut = checkOut,
            GuestCount = guestCount,
            RoomType = roomType,
            Status = "Confirmed",
            Email = email,
            TotalPrice = total
        };

        _reservationRepo.Add(reservation);

        Console.WriteLine($"[LOG] Reservation {reservation.Id} created.");

        return reservation.Id;
    }

    public Reservation? GetReservation(string id)
    {
        return _reservationRepo.GetById(id);
    }

    public List<Reservation> GetAllReservations()
    {
        return _reservationRepo.GetAll();
    }

    public static List<Room> GetRooms() => _rooms;

    public static void Reset()
    {
        _counter = 0;
    }
}
