FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/ApiGateway/CurrencyRates.ApiGateway/CurrencyRates.ApiGateway.csproj", "src/Services/ApiGateway/CurrencyRates.ApiGateway/"]
COPY ["src/Shared/CurrencyRates.Shared.Infrastructure/CurrencyRates.Shared.Infrastructure.csproj", "src/Shared/CurrencyRates.Shared.Infrastructure/"]
COPY ["src/Shared/CurrencyRates.Shared.Contracts/CurrencyRates.Shared.Contracts.csproj", "src/Shared/CurrencyRates.Shared.Contracts/"]
RUN dotnet restore "src/Services/ApiGateway/CurrencyRates.ApiGateway/CurrencyRates.ApiGateway.csproj"
COPY . .
WORKDIR "/src/src/Services/ApiGateway/CurrencyRates.ApiGateway"
RUN dotnet build "CurrencyRates.ApiGateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CurrencyRates.ApiGateway.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CurrencyRates.ApiGateway.dll"]
