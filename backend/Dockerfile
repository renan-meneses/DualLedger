FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY DualLedger.sln ./
COPY src/DualLedger.Domain/*.csproj src/DualLedger.Domain/
COPY src/DualLedger.Application/*.csproj src/DualLedger.Application/
COPY src/DualLedger.Infrastructure/*.csproj src/DualLedger.Infrastructure/
COPY src/DualLedger.WebApi/*.csproj src/DualLedger.WebApi/

RUN dotnet restore src/DualLedger.WebApi/DualLedger.WebApi.csproj

COPY . .
RUN dotnet publish src/DualLedger.WebApi/DualLedger.WebApi.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app .
ENTRYPOINT ["dotnet", "DualLedger.WebApi.dll"]
