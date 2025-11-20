using BlazingPizza.Model;
using Microsoft.EntityFrameworkCore;

namespace BlazingPizza.Data;

public static class SeedData
{
    public static void Initialize(PizzaStoreContext db)
    {

        if (db.Specials.Any()) return;

        db.Specials.AddRange(
            new PizzaSpecial
            {
                Name = "Basic Cheese Pizza",
                Description = "Plain cheese pizza",
                BasePrice = 9.99m,
                ImageUrl = "img/pizzas/cheese.jpg"
            },
            new PizzaSpecial
            {
                Name = "Pepperoni",
                Description = "Pepperoni slices",
                BasePrice = 10.99m,
                ImageUrl = "img/pizzas/pepperoni.jpg"
            },
            new PizzaSpecial
            {
                Name = "Margherita",
                Description = "Fresh basil and tomatoes",
                BasePrice = 11.99m,
                ImageUrl = "img/pizzas/margherita.jpg"
            },
            new PizzaSpecial
            {
                Name = "Hawaiian",
                Description = "Ham and pineapple",
                BasePrice = 12.99m,
                ImageUrl = "img/pizzas/hawaiian.jpg"
            },
            new PizzaSpecial
            {
                Name = "Mushroom",
                Description = "Mushroom and cheese",
                BasePrice = 12.99m,
                ImageUrl = "img/pizzas/mushroom.jpg"
            }
        );

        db.Toppings.AddRange(
            new Topping { Name = "Extra Cheese", Description="More cheese!", Price = 1.50m },
            new Topping { Name = "Pepperoni", Description="Classic pepperoni", Price = 1.25m },
            new Topping { Name = "Basil", Description="Fresh basil leaves", Price = 0.75m },
            new Topping { Name = "Ham", Description="Smoked ham slices", Price = 1.50m },
            new Topping { Name = "Pineapple", Description="Sweet pineapple chunks", Price = 1.00m },
            new Topping { Name = "Tomatoes", Description="Fresh tomato slices", Price = 0.75m },
            new Topping { Name = "Olives", Description="Black olives", Price = 0.75m }
        );

        db.SaveChanges();
    }
}
