using ECommercePortal.Models;
using Microsoft.AspNetCore.Routing.Constraints;

namespace ECommercePortal.Models;
public class CartItem
{
    public Product? Product{get;set;}
    public int Quantity{get;set;}
    public Double unitPrice
    {
        get
        {
            return Product.Price;
        }
    }
    public double TotalAmount
    {
        get
        {
            return Product.Price * Quantity;
        }
    }
    public override string ToString()
    {
        return base.ToString();
    }
}