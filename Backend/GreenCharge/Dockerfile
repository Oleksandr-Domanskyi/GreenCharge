FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Restore first, so the packages layer is reused while only code changes.
COPY GreenCharge.API/GreenCharge.API.csproj GreenCharge.API/
COPY GreenCharge.Application/GreenCharge.Application.csproj GreenCharge.Application/
COPY GreenCharge.Core/GreenCharge.Core.csproj GreenCharge.Core/
COPY GreenCharge.Infrastructure/GreenCharge.Infrastructure.csproj GreenCharge.Infrastructure/
RUN dotnet restore GreenCharge.API/GreenCharge.API.csproj

COPY . .
RUN dotnet publish GreenCharge.API/GreenCharge.API.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .

# The connection string comes from the environment: ConnectionStrings__DefaultConnection.
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "GreenCharge.API.dll"]
