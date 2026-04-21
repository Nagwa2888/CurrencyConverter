FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CurrencyConverter.slnx", "./"]
COPY ["CurrencyConverter.Api/CurrencyConverter.Api.csproj", "CurrencyConverter.Api/"]
COPY ["CurrencyConverter.Application/CurrencyConverter.Application.csproj", "CurrencyConverter.Application/"]
COPY ["CurrencyConverter.Domain/CurrencyConverter.Domain.csproj", "CurrencyConverter.Domain/"]
COPY ["CurrencyConverter.Infrastructure/CurrencyConverter.Infrastructure.csproj", "CurrencyConverter.Infrastructure/"]

RUN dotnet restore "CurrencyConverter.Api/CurrencyConverter.Api.csproj"

COPY . .
RUN dotnet publish "CurrencyConverter.Api/CurrencyConverter.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "CurrencyConverter.Api.dll"]
