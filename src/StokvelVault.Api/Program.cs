using Microsoft.EntityFrameworkCore;
using StokvelVault.Application.Interfaces;
using StokvelVault.Application.Services;
using StokvelVault.Infrastructure.Documents;
using StokvelVault.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Store SQLite in /tmp on Linux containers (like Render) so it is always writable, or locally on Windows
var dbPath = OperatingSystem.IsLinux()
    ? "/tmp/stokvelvault.db"
    : "stokvelvault.db";

builder.Services.AddDbContext<StokvelDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddScoped<IStokvelDbContext>(sp => sp.GetRequiredService<StokvelDbContext>());
builder.Services.AddScoped<StokvelLedgerService>();
builder.Services.AddScoped<IStatementGenerator, QuestPdfStatementGenerator>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StokvelDbContext>();
    await DatabaseSeeder.SeedAsync(db);
}

// Enable Swagger in Production so anyone opening your live Render link can test the API
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "StokvelVault API v1");
    c.RoutePrefix = string.Empty;
});

app.UseAuthorization();
app.MapControllers();

app.Run();
