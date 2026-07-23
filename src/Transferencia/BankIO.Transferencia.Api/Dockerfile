FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY . .
RUN dotnet restore "src/Transferencia/BankIO.Transferencia.Api/BankIO.Transferencia.Api.csproj"
RUN dotnet publish "src/Transferencia/BankIO.Transferencia.Api/BankIO.Transferencia.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BankIO.Transferencia.Api.dll"]
