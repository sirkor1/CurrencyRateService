FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/Migration/CurrencyRates.Migration/CurrencyRates.Migration.csproj", "src/Services/Migration/CurrencyRates.Migration/"]
RUN dotnet restore "src/Services/Migration/CurrencyRates.Migration/CurrencyRates.Migration.csproj"
COPY . .
WORKDIR "/src/src/Services/Migration/CurrencyRates.Migration"
RUN dotnet build "CurrencyRates.Migration.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CurrencyRates.Migration.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CurrencyRates.Migration.dll"]
