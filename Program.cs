using Microsoft.EntityFrameworkCore;
using WEBAPIUSINGSPCRUDAPP.Middleware;
using WEBAPIUSINGSPCRUDAPP.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AptonlineContext>(options => options.UseSqlServer("Data Source=localhost;Initial Catalog=APTONLINE;Integrated Security=True;Encrypt=False;Trust Server Certificate=true;"));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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
app.UseMiddleware<IloggerMiddleware>();
app.MapControllers();

app.Run();
