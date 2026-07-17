using BankIO.Tarifas.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

var host = builder.Build();

host.MigrateDatabase();

host.Run();
