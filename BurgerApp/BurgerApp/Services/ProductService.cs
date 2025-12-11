using System.Collections.Generic;
using BurgerApp.Models;
namespace BurgerApp.Services;


public class ProductService
{
    public List<Product> Products { get; set; }

    public ProductService()
    {
        Products = new List<Product>()
        {
            new Product { Id = 1, Name = "Classic Burger", Price = "6.5" },
            new Product { Id = 2, Name = "Cheese Burger", Price = "7.5" },
            new Product { Id = 3, Name = "Chicken Burger", Price = "5.5" }

        };
    }

    public List<Product> GetAll()
    {
        return Products;
    }

    public Product GetById(int id)
    {
        return Products.Find(p=>p.Id == id);
    }
}
