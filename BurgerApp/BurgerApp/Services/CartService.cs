using System;
using System.Collections.Generic;
using BurgerApp.Models;
namespace BurgerApp.Services;

public class CartService
{
    public List<CartItem> Cart { get; set; }

    public CartService()
    {
        Cart = new List<CartItem>();
    }
}