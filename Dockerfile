# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy solution and project files
COPY *.sln .
COPY LIS.Core/*.csproj LIS.Core/
COPY LIS.Tests/*.csproj LIS.Tests/
COPY LIS.Console/*.csproj LIS.Console/

# Restore dependencies
RUN dotnet restore

# Copy all source files
COPY . .

# Build the app
RUN dotnet build -c Release --no-restore

# Run tests
RUN dotnet test --no-build -c Release --verbosity normal

# Publish the app
RUN dotnet publish LIS.Console/LIS.Console.csproj -c Release -o /app --no-build

# Runtime Stage
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .

# Entry point for the console app
ENTRYPOINT ["dotnet", "LIS.Console.dll"]
