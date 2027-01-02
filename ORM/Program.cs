
using Microsoft.EntityFrameworkCore;
using Products.Data ;
using Products.Entities ;

class Program
{
    static async Task Main(string[] args)
    {
        using var context = new ProductDbContext();

        Console.WriteLine("Transflower Product Management");
        Console.WriteLine("--------------------------------");

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n1. Add Product");
            Console.WriteLine("2. Display Products");
            Console.WriteLine("3. Update Product");
            Console.WriteLine("4. Delete Product");
            Console.WriteLine("5. Exit");

            Console.Write("\nEnter choice: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await AddProduct(context);
                    break;

                case "2":
                    await DisplayProducts(context);
                    break;

                case "3":
                    await UpdateProduct(context);
                    break;

                case "4":
                    await DeleteProduct(context);
                    break;

                case "5":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    // INSERT
    static async Task AddProduct(ProductDbContext context)
    {
        Console.Write("Enter Product Name: ");
        string? name = Console.ReadLine();

        Console.Write("Enter Price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            Console.WriteLine("Invalid Price!");
            return;
        }

        Console.Write("Enter Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int quantity))
        {
            Console.WriteLine("Invalid Quantity!");
            return;
        }

        Console.Write("Enter Category: ");
        string? category = Console.ReadLine();

        Product product = new Product
        {
            ProductName = name,
            Price = price,
            Quantity = quantity,
            Category = category
        };

        context.Product.Add(product);

        await context.SaveChangesAsync();

        Console.WriteLine(
            $"Product Added Successfully. ID: {product.ProductID}");
    }

    // SELECT
    static async Task DisplayProducts(ProductDbContext context)
    {
        var products = await context.Product.ToListAsync();

        Console.WriteLine("\nProduct Records");
        Console.WriteLine("------------------------------------------------");

        Console.WriteLine(
            "ID | ProductName | Price | Quantity | Category");

        Console.WriteLine("------------------------------------------------");

        foreach (var product in products)
        {
            Console.WriteLine(
                $"{product.ProductID} | {product.ProductName} | {product.Price} | {product.Quantity} | {product.Category}");
        }
    }

    // UPDATE
    static async Task UpdateProduct(ProductDbContext context)
    {
        Console.Write("Enter Product ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Product ID.");
            return;
        }

        var product = await context.Product.FindAsync(id);

        if (product == null)
        {
            Console.WriteLine("Product Not Found!");
            return;
        }

        Console.Write("Enter New Product Name: ");
        product.ProductName = Console.ReadLine();

        Console.Write("Enter New Price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            Console.WriteLine("Invalid Price!");
            return;
        }

        product.Price = price;

        Console.Write("Enter New Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int quantity))
        {
            Console.WriteLine("Invalid Quantity!");
            return;
        }

        product.Quantity = quantity;

        Console.Write("Enter New Category: ");
        product.Category = Console.ReadLine();

        await context.SaveChangesAsync();

        Console.WriteLine("Product Updated Successfully!");
    }

    // DELETE
    static async Task DeleteProduct(ProductDbContext context)
    {
        Console.Write("Enter Product ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Product ID.");
            return;
        }

        var product = await context.Product.FindAsync(id);

        if (product == null)
        {
            Console.WriteLine("Product Not Found!");
            return;
        }

        context.Product.Remove(product);

        await context.SaveChangesAsync();

        Console.WriteLine("Product Deleted Successfully!");
    }
}
