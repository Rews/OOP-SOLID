namespace OOP_SOLID.SOLID.D;

public class SmsService : INotificationService
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"Sending sms with message: {message}");
    }
}