using NotificationService;
using OrderService;

public class Program
{
    public static void Main(string [] args)
    {
        Notification N1 = new Notification();
        PlaceOrder order = new PlaceOrder();

        Console.WriteLine("SingleCaste Delegate");
        order.Order(N1.SendEmail);
        order.Order(N1.SendSMS);
        order.Order(N1.SendWhatsapp);


        Console.WriteLine("Multicaste Delegate");
        Notify N2 = N1.SendEmail;
        N2+=N1.SendSMS;
        N2+=N1.SendWhatsapp;
        order.Order(N2);

    }
}
