namespace HotelReservation.Services;

using HotelReservation.Models;

public class ReservationDomainService
{
    public void ValidateCapacity(Room room, int guestCount)
    {
        if (guestCount > room.MaxGuests)
            throw new Exception($"Room {room.Id} max capacity is {room.MaxGuests}");
    }

    public void ValidateAvailability(string roomId, DateTime checkIn, DateTime checkOut, List<Reservation> existingReservations)
    {
        var isAvailable = !existingReservations.Any(r =>
            r.RoomId == roomId &&
            r.Status != "Cancelled" &&
            r.CheckIn < checkOut &&
            r.CheckOut > checkIn);

        if (!isAvailable)
            throw new Exception($"Room {roomId} is not available for {checkIn:dd/MM} -> {checkOut:dd/MM}");
    }
}
