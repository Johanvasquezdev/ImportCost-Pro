FROM node:24-bookworm-slim AS assets
WORKDIR /src
COPY package*.json ./
RUN npm ci --no-audit --no-fund
COPY . .
RUN npm test && npm run build:css

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["ImportCost-Pro.Web/ImportCost Pro.csproj", "ImportCost-Pro.Web/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Persistence/Persistence.csproj", "Persistence/"]
RUN dotnet restore "ImportCost-Pro.Web/ImportCost Pro.csproj"
COPY . .
COPY --from=assets /src/ImportCost-Pro.Web/wwwroot/css/tailwind.css ImportCost-Pro.Web/wwwroot/css/tailwind.css
COPY --from=assets /src/ImportCost-Pro.Web/wwwroot/ocr ImportCost-Pro.Web/wwwroot/ocr
RUN dotnet publish "ImportCost-Pro.Web/ImportCost Pro.csproj" --no-restore -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080 ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
COPY --from=build /app/publish .
RUN mkdir -p /app/data/keys && chown -R $APP_UID /app/data
USER $APP_UID
ENTRYPOINT ["dotnet", "ImportCost Pro.dll"]
