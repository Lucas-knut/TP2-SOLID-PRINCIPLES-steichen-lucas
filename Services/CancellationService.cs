namespace HotelReservation.Services;

using HotelReservation.Models;

public class CancellationService
{
    private readonly ICancellationPolicy _policy;

    public CancellationService(ICancellationPolicy policy)
    {
        _policy = policy;
    }

    public CancellationService() : this(new FlexiblePolicy()) { }

    public decimal CalculateRefund(Reservation reservation, DateTime now)
    {
        var policy = ResolvePolicyFromReservation(reservation);
        return policy.CalculateRefund(reservation, now);
    }

    public void CancelReservation(Reservation reservation, DateTime now)
    {
        var refund = CalculateRefund(reservation, now);
        reservation.Cancel();
        Console.WriteLine(
            $"[OK] Reservation {reservation.Id} cancelled " +
            $"({reservation.CancellationPolicy} policy: " +
            $"{(refund == reservation.TotalPrice ? "full" : "partial")} refund of {refund:F2} EUR)");
    }

    private static ICancellationPolicy ResolvePolicyFromReservation(Reservation reservation)
    {
        return reservation.CancellationPolicy switch
        {
            "Flexible" => new FlexiblePolicy(),
            "Moderate" => new ModeratePolicy(),
            "Strict" => new StrictPolicy(),
            "NonRefundable" => new NonRefundablePolicy(),
            _ => throw new ArgumentException($"Unknown cancellation policy: {reservation.CancellationPolicy}")
        };
    }
}
