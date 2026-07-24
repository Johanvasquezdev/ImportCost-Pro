# =======================================================
# Dockerfile para ImportCost Pro (.NET 9 + TailwindCSS v4)
# =======================================================

# Stage 1: Build Stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Install Node.js for TailwindCSS compilation
RUN apt-get update && apt-get install -y curl && \
    curl -fsSL https://deb.nodesource.com/setup_20.x | bash - && \
    apt-get install -y nodejs && \
    rm -rf /var/lib/apt/lists/*

# Copy package files for npm caching
COPY package*.json ./

# Copy project files for dotnet restore caching
COPY ["ImportCost-Pro.Web/ImportCost Pro.csproj", "ImportCost-Pro.Web/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Persistence/Persistence.csproj", "Persistence/"]

# Restore dotnet packages & npm packages
RUN dotnet restore "ImportCost-Pro.Web/ImportCost Pro.csproj"
RUN npm ci || npm install

# Copy full source code
COPY . .

# Build TailwindCSS v4 styles
RUN npm run build:css

# Publish .NET app in Release mode
RUN dotnet publish "ImportCost-Pro.Web/ImportCost Pro.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Create directory for persistent SQLite database
RUN mkdir -p /app/data && chown -R 1000:1000 /app/data

# Environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/ImportCostPro.db"

# Expose port
EXPOSE 8080

# Copy published binaries from build stage
COPY --from=build /app/publish .

# Set container entrypoint
ENTRYPOINT ["dotnet", "ImportCost Pro.dll"]
