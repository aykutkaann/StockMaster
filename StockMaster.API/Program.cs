using Microsoft.EntityFrameworkCore;
using StockMaster.Infrastructure;
using StockMaster.Application;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();


app.UseMiddleware<StockMaster.API.Middlewares.ErrorHandlerMiddleware>();

app.MapControllers();

app.MapControllers();

app.Run();
