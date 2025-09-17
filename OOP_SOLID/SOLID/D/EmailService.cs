namespace OOP_SOLID.SOLID.D;

public class EmailService : INotificationService
{
    // public void SendMail(string message)
    // {   
    //     Console.WriteLine($"Sending email with message: {message}");
    // }

    public void SendNotification(string message)
    {
        Console.WriteLine($"Sending email with message: {message}");
    }
}