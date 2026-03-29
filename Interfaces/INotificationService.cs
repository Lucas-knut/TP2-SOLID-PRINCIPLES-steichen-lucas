namespace HotelReservation.Interfaces;

public interface IEmailSender
{
    void SendEmail(string to, string subject, string body);
}

public interface ISmsSender
{
    void SendSms(string phoneNumber, string message);
}

public interface IPushNotifier
{
    void SendPushNotification(string deviceId, string message);
}

public interface ISlackNotifier
{
    void SendSlackMessage(string channel, string message);
}

public interface INotificationService : IEmailSender, ISmsSender, IPushNotifier, ISlackNotifier
{
}
