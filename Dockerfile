# Use the official .NET 10 SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy central package file
COPY ["Directory.Packages.props", "."]

# Copy all csproj files (Note: Domain now has a capital D)
COPY ["src/EthiopianHealthcare.Api/EthiopianHealthcare.Api.csproj", "src/EthiopianHealthcare.Api/"]
COPY ["src/EthiopianHealthcare.Application/EthiopianHealthcare.Application.csproj", "src/EthiopianHealthcare.Application/"]
COPY ["src/EthiopianHealthcare.Domain/EthiopianHealthcare.Domain.csproj", "src/EthiopianHealthcare.Domain/"]
COPY ["src/EthiopianHealthcare.Infrastructure/EthiopianHealthcare.Infrastructure.csproj", "src/EthiopianHealthcare.Infrastructure/"]
COPY ["src/EthiopianHealthcare.Contracts/EthiopianHealthcare.Contracts.csproj", "src/EthiopianHealthcare.Contracts/"]
COPY ["src/EthiopianHealthcare.Utility/EthiopianHealthcare.Utility.csproj", "src/EthiopianHealthcare.Utility/"]

# Restore dependencies
RUN dotnet restore "src/EthiopianHealthcare.Api/EthiopianHealthcare.Api.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/src/EthiopianHealthcare.Api"
RUN dotnet publish "EthiopianHealthcare.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Use the ASP.NET runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EthiopianHealthcare.Api.dll"]