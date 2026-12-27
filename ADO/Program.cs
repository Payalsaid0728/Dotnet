using folder.Repositories;
using folder;

internal static class Program
{
    private static void Main()
    {
//  Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING")?? 
        var connectionString = "Server=localhost;Port=3306;Database=Product;User=root;Password=NewMysql@12345;";
        var userRepository = new UserRepository(connectionString);
        userRepository.Initialize();

        var uiManager = new UIManager(userRepository);
        uiManager.Run();
    }
}
