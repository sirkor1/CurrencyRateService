FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/Finance/CurrencyRates.Finance.API/CurrencyRates.Finance.API.csproj", "src/Services/Finance/CurrencyRates.Finance.API/"]
COPY ["src/Services/Finance/CurrencyRates.Finance.Application/CurrencyRates.Finance.Application.csproj", "src/Services/Finance/CurrencyRates.Finance.Application/"]
COPY ["src/Services/Finance/CurrencyRates.Finance.Domain/CurrencyRates.Finance.Domain.csproj", "src/Services/Finance/CurrencyRates.Finance.Domain/"]
COPY ["src/Services/Finance/CurrencyRates.Finance.Infrastructure/CurrencyRates.Finance.Infrastructure.csproj", "src/Services/Finance/CurrencyRates.Finance.Infrastructure/"]
COPY ["src/Shared/CurrencyRates.Shared.Contracts/CurrencyRates.Shared.Contracts.csproj", "src/Shared/CurrencyRates.Shared.Contracts/"]
COPY ["src/Shared/CurrencyRates.Shared.Infrastructure/CurrencyRates.Shared.Infrastructure.csproj", "src/Shared/CurrencyRates.Shared.Infrastructure/"]
RUN dotnet restore "src/Services/Finance/CurrencyRates.Finance.API/CurrencyRates.Finance.API.csproj"
COPY . .
WORKDIR "/src/src/Services/Finance/CurrencyRates.Finance.API"
RUN dotnet build "CurrencyRates.Finance.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CurrencyRates.Finance.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CurrencyRates.Finance.API.dll"]
