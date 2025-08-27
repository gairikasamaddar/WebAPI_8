using Newtonsoft.Json;
using System.Xml;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        // Custom endpoint using Newtonsoft.Json
        app.MapGet("/weather", () =>
        {
            var forecast = new
            {
                Date = DateTime.Now,
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = "Sunny"
            };

            // Serialize using Newtonsoft.Json
            string json = JsonConvert.SerializeObject(forecast, Newtonsoft.Json.Formatting.Indented);
            return Results.Content(json, "application/json");
        });

        app.Run();
    }
}