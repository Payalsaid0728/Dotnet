namespace ReflectionDemo;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Employee()
    {
        Id = 1;
        Name = "Rahul";
    }

    public void DisplayDetails()
    {
        Console.WriteLine("Employee ID: " + Id);
        Console.WriteLine("Employee Name: " + Name);
    }

    public void SayHello()
    {
        Console.WriteLine("Hello, I am " + Name);
    }
}