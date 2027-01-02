using System.ComponentModel;
using System.Runtime.CompilerServices;

public class Program
{
    public static void Main(string[]args)
    {
        Product [] products =
        {
            new Product(1,"Laptop",50000),
            new Product(2,"Camera",2000)
        };

    for(int i =0;i<products.Length;i++)
        {
            Console.WriteLine($"{products[i].ID} {products[i].Name} {products[i].Price}");
        }    
    }

    
}
