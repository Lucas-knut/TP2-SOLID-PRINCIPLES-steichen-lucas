namespace HotelReservation.Services;

using HotelReservation.Models;

public interface IReservationStore
{
    void Add(Reservation reservation);
    Reservation? GetById(string id);
    List<Reservation> GetAll();
}

public interface ILogger
{
    void Log(string message);
}
