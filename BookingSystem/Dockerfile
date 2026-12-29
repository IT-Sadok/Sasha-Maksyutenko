FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY BookingSystem.Domain/BookingSystem.Domain.csproj BookingSystem.Domain/
COPY BookingSystem.Application/BookingSystem.Application.csproj BookingSystem.Application/
COPY BookingSystem.Infrastructure/BookingSystem.Infrastructure.csproj BookingSystem.Infrastructure/
COPY BookingSystem.API/BookingSystem.API.csproj BookingSystem.API/
COPY BookingSystem.Tests/BookingSystem.Tests.csproj BookingSystem.Tests/
COPY BookingSystem.slnx .
RUN dotnet restore BookingSystem.slnx

COPY . .
RUN dotnet publish BookingSystem.API/BookingSystem.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "BookingSystem.API.dll"]
