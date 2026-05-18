using Microsoft.EntityFrameworkCore;

namespace New_API.Models;

public class Pizza
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}

class PizzaDB : DbContext
{
    public PizzaDB(DbContextOptions<PizzaDB> options) : base(options) { }
    public DbSet<Pizza> Pizzas { get; set; } = null!;
}
