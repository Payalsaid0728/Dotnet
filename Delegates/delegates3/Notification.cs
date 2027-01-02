using System.Runtime.CompilerServices;

namespace NotificationService;
public class Notification
{
    public void SendEmail()
    {
        Console.WriteLine("Email sends Successfully");
    }

    public void SendSMS()
    {
        Console.WriteLine("SMS sends Successfully");
    }

    public void SendWhatsapp()
    {
        Console.WriteLine("Whatasapp msg send successfully");
    }
}