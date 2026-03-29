namespace HotelReservation.Services;

using HotelReservation.Repositories;

public class BillingService
{
    private readonly IReservationQueryRepository _repo;

    public BillingService(IReservationQueryRepository repo)
    {
        _repo = repo;
    }

    public decimal GetRevenueForPeriod(DateTime from, DateTime to)
    {
        return _repo.GetTotalRevenue(from, to);
    }
}
