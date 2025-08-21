using CountriesAndCitiesApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=(localdb)\\MSSQLLocalDB;Database=CountriesAndCitiesDB;Trusted_Connection=True;";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

app.MapGet("/", () => "Countries & Cities API работает ??");


app.MapGet("/countries", async (ApplicationDbContext db) =>
    await db.Countries.ToListAsync());

app.MapGet("/countries/{id:int}", async (int id, ApplicationDbContext db) =>
{
    var country = await db.Countries.FindAsync(id);
    return country is not null ? Results.Ok(country) : Results.NotFound();
});

app.MapGet("/cities", async (ApplicationDbContext db) =>
    await db.Cities.ToListAsync());

app.MapGet("/cities/{id:int}", async (int id, ApplicationDbContext db) =>
{
    var city = await db.Cities.FindAsync(id);
    return city is not null ? Results.Ok(city) : Results.NotFound();
});

app.Run();
