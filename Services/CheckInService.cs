namespace HotelReservation.Services;

using HotelReservation.Models;

public class CheckInService
{
    private readonly Dictionary<string, CacheEntry> _cache = new();
    private readonly Dictionary<string, Reservation> _dataStore;

    public CheckInService(Dictionary<string, Reservation> dataStore)
    {
        _dataStore = dataStore;
    }

    public void ProcessCheckIn(Reservation reservation)
    {
        if (reservation.Status != "Confirmed")
            throw new Exception($"Cannot check in: reservation is {reservation.Status}");

        ApplyLateCheckInFeeIfNeeded(reservation);
        reservation.Status = "CheckedIn";
        UpdateCache(reservation.Id, "CheckedIn");
        SendOccupancyNotification(reservation.RoomId, true);
    }

    public void ProcessCheckOut(Reservation reservation)
    {
        if (reservation.Status != "CheckedIn")
            throw new Exception($"Cannot check out: reservation is {reservation.Status}");

        reservation.Status = "CheckedOut";
        RemoveFromCache(reservation.Id);
        SendOccupancyNotification(reservation.RoomId, false);
    }

    private void ApplyLateCheckInFeeIfNeeded(Reservation reservation)
    {
        var lateCheckInFee = 25m;
        if (DateTime.Now.Hour >= 22)
            reservation.TotalPrice += lateCheckInFee;
    }

    private void UpdateCache(string reservationId, string status)
    {
        if (_cache.ContainsKey(reservationId))
            _cache.Remove(reservationId);
        _cache[reservationId] = new CacheEntry(DateTime.Now, status);
    }

    private void RemoveFromCache(string reservationId)
    {
        if (_cache.ContainsKey(reservationId))
            _cache.Remove(reservationId);
    }

    private void SendOccupancyNotification(string roomId, bool isOccupied)
    {
        var status = isOccupied ? "occupied" : "free";
        Console.WriteLine($"[SMS] Room {roomId} is now {status}");
    }
}
