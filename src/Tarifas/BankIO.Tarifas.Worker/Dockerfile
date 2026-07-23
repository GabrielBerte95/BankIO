FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY . .
RUN dotnet restore "src/Tarifas/BankIO.Tarifas.Worker/BankIO.Tarifas.Worker.csproj"
RUN dotnet publish "src/Tarifas/BankIO.Tarifas.Worker/BankIO.Tarifas.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BankIO.Tarifas.Worker.dll"]
