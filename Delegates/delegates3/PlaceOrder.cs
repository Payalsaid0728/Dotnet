namespace OrderService;
using NotificationService;

delegate void Notify();
class PlaceOrder
{
    public void Order(Notify notify){
        Console.WriteLine("Order Placed Successfully");
        notify();
    }
}