FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/User/CurrencyRates.User.API/CurrencyRates.User.API.csproj", "src/Services/User/CurrencyRates.User.API/"]
COPY ["src/Services/User/CurrencyRates.User.Application/CurrencyRates.User.Application.csproj", "src/Services/User/CurrencyRates.User.Application/"]
COPY ["src/Services/User/CurrencyRates.User.Domain/CurrencyRates.User.Domain.csproj", "src/Services/User/CurrencyRates.User.Domain/"]
COPY ["src/Services/User/CurrencyRates.User.Infrastructure/CurrencyRates.User.Infrastructure.csproj", "src/Services/User/CurrencyRates.User.Infrastructure/"]
COPY ["src/Shared/CurrencyRates.Shared.Contracts/CurrencyRates.Shared.Contracts.csproj", "src/Shared/CurrencyRates.Shared.Contracts/"]
COPY ["src/Shared/CurrencyRates.Shared.Infrastructure/CurrencyRates.Shared.Infrastructure.csproj", "src/Shared/CurrencyRates.Shared.Infrastructure/"]
RUN dotnet restore "src/Services/User/CurrencyRates.User.API/CurrencyRates.User.API.csproj"
COPY . .
WORKDIR "/src/src/Services/User/CurrencyRates.User.API"
RUN dotnet build "CurrencyRates.User.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CurrencyRates.User.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CurrencyRates.User.API.dll"]
