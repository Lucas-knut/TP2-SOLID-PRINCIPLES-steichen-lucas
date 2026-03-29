namespace HotelReservation.Repositories;

using HotelReservation.Models;

public interface IReservationQueryRepository
{
    Reservation? GetById(string id);
    List<Reservation> GetAll();
    List<Reservation> GetByDateRange(DateTime from, DateTime to);
    List<Reservation> GetByGuest(string guestName);
    decimal GetTotalRevenue(DateTime from, DateTime to);
    Dictionary<string, int> GetOccupancyStats(DateTime from, DateTime to);
}

public interface IReservationCommandRepository
{
    void Add(Reservation reservation);
    void Update(Reservation reservation);
    void Delete(string id);
}

public interface IReservationRepository : IReservationQueryRepository, IReservationCommandRepository
{
}
