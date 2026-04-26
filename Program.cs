using Microsoft.EntityFrameworkCore;
using NikiaWebApi.Data;
using NikiaWebApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "Nikia Walters Web API";
    config.Version = "v1";
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();

    if (!context.StudentInfos.Any())
    {
        context.StudentInfos.Add(new StudentInfo
        {
            FullName = "Nikia Walters",
            CollegeProgram = "University of Cincinnati - IT Certificate Program",
            YearInProgram = "Freshman",
            FavoriteMajorCourse = "System Administration",
            FavoriteElectiveCourse = "IT 1050 Fundamentals of Info Tech"
        });
    }

    if (!context.Favorites.Any())
    {
        context.Favorites.Add(new Favorite
        {
            Fireworks = "Artillery shells and finales",
            FavoriteBands = "Metallica, AC/DC, and Lynyrd Skynyrd",
            FavoriteNascarDrivers = "Dale Earnhardt Jr. and Chase Elliott",
            FavoriteFootballTeam = "Cincinnati Bengals",
            FavoriteRollerCoasters = "The Beast and Mystic Timbers"
        });
    }

    context.SaveChanges();
}

app.UseOpenApi();
app.UseSwaggerUi();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
