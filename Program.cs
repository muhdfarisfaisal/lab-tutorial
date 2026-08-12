var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/status", () => new
{
    status = "Healthy",
    currentUtcTimestamp = DateTime.UtcNow,
    applicationVersion = "1.0.0"
});

var orderService = new OrderService();

app.MapGet("/price", (
    decimal subtotal,
    string customerType,
    bool hasCoupon) =>
{
    var total = orderService.CalculateFinalAmount(
        subtotal,
        customerType,
        hasCoupon);

    return Results.Ok(new
    {
        subtotal,
        customerType,
        hasCoupon,
        total
    });
});

var reportService = new CustomerReportService();

app.MapGet("/customer-report", (
    string customerName,
    string customerType,
    decimal amount,
    bool isActive) =>
{
    var report = reportService.GenerateReport(
        customerName,
        customerType,
        amount,
        isActive);

    return Results.Ok(new
    {
        report
    });
});

app.MapGet("/performance-test", (int size) =>
{
    var performanceService = new PerformanceService();

    var source =
        Enumerable.Range(1, size).ToList();

    var lookup =
        Enumerable.Range(size / 2, size).ToList();

    var stopwatch =
        System.Diagnostics.Stopwatch.StartNew();

    int matches =
        performanceService.CountMatches(
            source,
            lookup);

    stopwatch.Stop();

    return Results.Ok(new
    {
        size,
        matches,
        elapsedMilliseconds =
            stopwatch.ElapsedMilliseconds
    });
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
