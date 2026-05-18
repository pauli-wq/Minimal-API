using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using New_API.Models;

var builder = WebApplication.CreateBuilder(args);

// cadena de conexion para la base de datos
var connectionString = builder.Configuration.GetConnectionString("Pizza") ?? "Data Source=Pizzas.db";

builder.Services.AddSqlite<PizzaDB>(connectionString);

builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PizzaStore API",
        Version = "v1",
        Description = "Making the Pizzas you love"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PizzaStore API V1");
    });
}

app.UseHttpsRedirection();

app.MapGet("pizzas", async (PizzaDB db) => await db.Pizzas.ToListAsync());

app.MapPost("/pizza", async (PizzaDB db, Pizza pizza) =>
    {
        await db.Pizzas.AddAsync(pizza);
        await db.SaveChangesAsync();
        return Results.Created($"/pizza/{pizza.Id}", pizza);
    });

app.MapGet("/pizza/{id}", async (PizzaDB db, int id) => db.Pizzas.FindAsync(id));

app.MapPut("/pizza/{id}", async (PizzaDB db, Pizza updatepizza, int id) =>
    {
        var pizza = await db.Pizzas.FindAsync(id);
        if (pizza is null) return Results.NotFound();
        pizza.Name = updatepizza.Name;
        pizza.Description = updatepizza.Description;
        await db.SaveChangesAsync();
        return Results.NoContent();
    });

app.MapDelete("/pizza/{id}", async (PizzaDB db, int id) =>
{
    var pizza = await db.Pizzas.FindAsync(id);
    if (pizza is null)
    {
        return Results.NotFound();
    }
    db.Pizzas.Remove(pizza);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.Run();
