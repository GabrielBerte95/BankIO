using BankIO.Tarifas.Application;
using BankIO.Tarifas.Infrastructure;
using BankIO.Tarifas.Infrastructure.Messaging;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddKafkaMessaging(builder.Configuration);

var host = builder.Build();

host.MigrateDatabase();

host.Run();
