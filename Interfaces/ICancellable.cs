namespace HotelReservation.Interfaces;

public interface IReservation
{
    string Id { get; }
    string GuestName { get; }
    string Status { get; }
    decimal TotalPrice { get; }
    decimal CalculateRefund();
}

public interface ICancellableReservation : IReservation
{
    void Cancel();
}

public interface ICancellable : ICancellableReservation { }
