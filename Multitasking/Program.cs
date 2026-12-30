// using System;
// using System.Threading.Tasks;

// class Program
// {
//     static void Main()
//     {
//         Task t1 = Task.Run(() =>
//         {
//             Console.WriteLine("Pizza is preparing...");
//         });
    

//         Task t2 = Task.Run(() =>
//         {
//             Console.WriteLine("Pasta is preparing...");
//         });

//         Task.WaitAll(t1, t2);

//         Console.WriteLine("All orders completed!");
//     }
// }


using System;
using System.Threading.Tasks;

// class Program
// {
//     static void Main()
//     {
//         Task task = new Task(() =>
//         {
//             Console.WriteLine("Task executing");

//             Task.Delay(2000).Wait();
//         });
        

//         Console.WriteLine("Status: " + task.Status);

//         task.Start();

//         Console.WriteLine("Status: " + task.Status);

//         task.Wait();

//         Console.WriteLine("Status: " + task.Status);
//     }
// }

using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Task t1 = Task.Run(async () =>
        {
            await Task.Delay(3000);
            Console.WriteLine("Customer details fetched");
        });

        Task t2 = Task.Run(async () =>
        {
            await Task.Delay(2000);
            Console.WriteLine("Product details fetched");
        });

        Task t3 = Task.Run(async () =>
        {
            await Task.Delay(1000);
            Console.WriteLine("Order details fetched");
        });

        Console.WriteLine("Waiting for all tasks...");

        await Task.WhenAll(t1, t2, t3);

        Console.WriteLine("All tasks completed!");
    }
}
