namespace OOP_SOLID.SOLID.D;

public class OrderProcessor(INotificationService service)
{
    // private EmailService _mailService = new EmailService();

    public void ProcessOrder(string orderId)
    {
        // _mailService.SendMail($"Order {orderId} has been processed");
        service.SendNotification($"Order {orderId} has been processed");
    }
}