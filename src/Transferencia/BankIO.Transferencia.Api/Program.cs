using BankIO.BuildingBlocks.AspNetCore.Authentication;
using BankIO.BuildingBlocks.AspNetCore.Swagger;
using BankIO.Transferencia.Api.Middleware;
using BankIO.Transferencia.Application;
using BankIO.Transferencia.Infrastructure;
using BankIO.Transferencia.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddKafkaMessaging(builder.Configuration);
builder.Services.AddBankIoJwtAuthentication(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddBankIoSwagger("BankIO - Transferência");

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<IdempotencyMiddleware>();

app.MapControllers();

app.MigrateDatabase();

app.Run();

public partial class Program;
