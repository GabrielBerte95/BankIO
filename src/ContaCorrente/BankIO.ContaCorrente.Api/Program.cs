using BankIO.BuildingBlocks.AspNetCore.Authentication;
using BankIO.BuildingBlocks.AspNetCore.Swagger;
using BankIO.ContaCorrente.Api.Middleware;
using BankIO.ContaCorrente.Application;
using BankIO.ContaCorrente.Infrastructure;
using BankIO.ContaCorrente.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddKafkaConsumer(builder.Configuration);
builder.Services.AddBankIoJwtAuthentication(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddBankIoSwagger("BankIO - Conta Corrente");

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<IdempotencyMiddleware>();

app.MapControllers();

app.MigrateDatabase();

app.Run();

public partial class Program;
