using Common.Auth;
using Microsoft.EntityFrameworkCore;
using Pagamenti.Business.Kafka;
using Pagamenti.Business.Services;
using Pagamenti.Data.Context;
using Pagamenti.Data.Repositories;
using Pagamenti.Repository.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Kafka: consumer (OrdineCreato) e producer (PagamentoCompletato / PagamentoFallito)
builder.Services.AddScoped<OrdineCreatoHandler>();
builder.Services.AddKafkaConsumerService<PagamentiKafkaTopics, PagamentiMessageHandlerFactory>(
    builder.Configuration);
builder.Services.AddKafkaProducerService<PagamentiProducerKafkaTopics, PagamentiProducerService>(
    builder.Configuration);

// Database
builder.Services.AddDbContext<PagamentiDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PagamentiDb")));

// Repository e Service
builder.Services.AddScoped<IPagamentoRepository, PagamentoRepository>();
builder.Services.AddScoped<IPagamentoService, PagamentoService>();

// Autenticazione JWT (stesso segreto/issuer/audience di Utenti)
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddControllers();

var app = builder.Build();

// Crea le tabelle se non esistono. Quando aggiungerai le migrations EF, sostituisci con Database.Migrate().
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<PagamentiDbContext>().Database.EnsureCreated();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
