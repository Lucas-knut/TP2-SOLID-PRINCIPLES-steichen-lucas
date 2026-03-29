namespace HotelReservation.Services;

using HotelReservation.Models;

public interface ICancellationPolicy
{
    decimal CalculateRefund(Reservation reservation, DateTime now);
}

public class FlexiblePolicy : ICancellationPolicy
{
    public decimal CalculateRefund(Reservation reservation, DateTime now)
    {
        var days = (reservation.CheckIn - now).Days;
        return days >= 1 ? reservation.TotalPrice : 0m;
    }
}

public class ModeratePolicy : ICancellationPolicy
{
    public decimal CalculateRefund(Reservation reservation, DateTime now)
    {
        var days = (reservation.CheckIn - now).Days;
        if (days >= 5) return reservation.TotalPrice;
        if (days >= 2) return reservation.TotalPrice * 0.5m;
        return 0m;
    }
}

public class StrictPolicy : ICancellationPolicy
{
    public decimal CalculateRefund(Reservation reservation, DateTime now)
    {
        var days = (reservation.CheckIn - now).Days;
        if (days >= 14) return reservation.TotalPrice;
        if (days >= 7) return reservation.TotalPrice * 0.5m;
        return 0m;
    }
}

public class NonRefundablePolicy : ICancellationPolicy
{
    public decimal CalculateRefund(Reservation reservation, DateTime now)
    {
        return 0m;
    }
}
