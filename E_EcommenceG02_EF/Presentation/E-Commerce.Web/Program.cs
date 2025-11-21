using Microsoft.EntityFrameworkCore;
using E.EcommenceG02.Infrastructure.Persistence;
using E.EcommenceG02.Infrastructure.Persistence.Data.Seeds;
using E.EcommenceG02.Core.Abstraction;
using E.EcommenceG02.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<StoreDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=store.db"));

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
  
    db.Database.EnsureCreated();
    DbInitializer.Initialize(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Ok("E.EcommenceG02 Web is running"));
app.Run();
