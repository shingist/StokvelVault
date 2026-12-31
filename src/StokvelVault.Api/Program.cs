using Microsoft.EntityFrameworkCore;
using StokvelVault.Application.Interfaces;
using StokvelVault.Application.Services;
using StokvelVault.Infrastructure.Persistence;
using StokvelVault.Infrastructure.Documents;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register SQLite database for local development
builder.Services.AddDbContext<StokvelDbContext>(options =>
    options.UseSqlite("Data Source=stokvelvault.db"));

builder.Services.AddScoped<IStokvelDbContext>(sp => sp.GetRequiredService<StokvelDbContext>());
builder.Services.AddScoped<StokvelLedgerService>();
builder.Services.AddScoped<IStatementGenerator, QuestPdfStatementGenerator>();

var app = builder.Build();

// Create database and seed South African test data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StokvelDbContext>();
    await DatabaseSeeder.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
