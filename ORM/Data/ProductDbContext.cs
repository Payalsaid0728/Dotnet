using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Products.Entities;
namespace Products.Data;

public class ProductDbContext: DbContext{
    public DbSet<Product> Product {get;set;}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string connectionString= "Server=localhost;Port=3306;Database=productdb; UserID=root;Password=NewMysql@12345;";
            optionsBuilder.UseMySQL(connectionString);
        }
    }
}