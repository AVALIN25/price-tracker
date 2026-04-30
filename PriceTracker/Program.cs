using Microsoft.EntityFrameworkCore;
using PriceTracker.Data;
using PriceTracker.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
{
  var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
  options.UseSqlite(connectionString);
});

builder.Services.AddHttpClient<IApartmentPriceParser, ApartmentPriceParser>(client =>
{
  client.Timeout = TimeSpan.FromSeconds(15);

  client.DefaultRequestHeaders.UserAgent.ParseAdd(
      "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
      "(KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
});

builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
  var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
  dbContext.Database.EnsureCreated();
}

app.Run();
