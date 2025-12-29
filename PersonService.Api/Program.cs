using Microsoft.EntityFrameworkCore;
using PersonService.Api.Services;
using PersonService.Application.Interfaces;
using PersonService.Infrastructure.Context;
using PersonService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=person.db"));
builder.Services.AddScoped<IPersonRepository, PersonRepositories>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapGrpcService<PersonGrpcService>();
app.MapGet("/", () => "gRPC Person Service is running");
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
