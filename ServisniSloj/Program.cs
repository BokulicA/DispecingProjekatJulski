using AplikacioniSloj;
using DomenskiSloj;
using Microsoft.EntityFrameworkCore;
using SlojPodataka.EF;
using SlojPodataka.Interfejsi;
using SlojPodataka.Repozitorijum;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Connection string iz appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Dependency Injection - EF Core DbContext
builder.Services.AddDbContext<TransportNaloziContext>(options =>
    options.UseSqlServer(connectionString));

// Dependency Injection - Repozitorijumi
builder.Services.AddScoped<IKorisnikRepo, KorisnikRepo>();
builder.Services.AddScoped<IVozacRepo, VozacRepo>();
builder.Services.AddScoped<IKamionRepo, KamionRepo>();
builder.Services.AddScoped<ITransportniNalogRepo, TransportniNalogRepo>();

// Dependency Injection - Domain Layer
builder.Services.AddScoped<PoslovnaPravila>();

// Dependency Injection - Application Layer (Servisi)
builder.Services.AddScoped<KorisnikServis>();
builder.Services.AddScoped<VozacServis>();
builder.Services.AddScoped<KamionServis>();
builder.Services.AddScoped<TransportniNalogServis>();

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

app.Run();
