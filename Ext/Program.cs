namespace Policy;
public class Program
{
    public static void Main(string [] args)
    {

        PolicyService service= new PolicyService();
        


    Policy p1 = new Policy(
    1,
    "POL-001",
    "Rahul Sharma",
    "Life Insurance",
    25000m,
    new DateTime(2026, 1, 1),
    new DateTime(2027, 1, 1),
    "Active");

// service.AddPolicy(p1);

Console.WriteLine(p1.IsActive());
Console.WriteLine(p1.IsExpired());
Console.WriteLine(p1.IsRenewable());
    }
}