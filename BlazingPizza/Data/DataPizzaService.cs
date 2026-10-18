namespace BlazingPizza.Data;

public class DataPizzaService
{
    public Task<DataPizza[]> GetPizzasAsync()
    {
        // Call your data access technology here
        DataPizza[] pizzas =
        {
            new DataPizza { PizzaId = 1, Name = "The Baconatorizor", Description = "It has EVERY kind of bacon", Price = 11.99M, Vegetarian = false, Vegan = false },
            new DataPizza { PizzaId = 2, Name = "Margherita", Description = "Traditional Italian pizza with tomatoes and basil", Price = 9.99M, Vegetarian = true, Vegan = false },
            new DataPizza { PizzaId = 3, Name = "Veggie Delight", Description = "It's like salad, but on a pizza", Price = 11.50M, Vegetarian = true, Vegan = true }
        };
        return Task.FromResult(pizzas);
    }
}
