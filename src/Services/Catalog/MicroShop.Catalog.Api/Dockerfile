FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY src/Services/Catalog/MicroShop.Catalog.Api/MicroShop.Catalog.Api.csproj src/Services/Catalog/MicroShop.Catalog.Api/
RUN dotnet restore src/Services/Catalog/MicroShop.Catalog.Api/MicroShop.Catalog.Api.csproj
COPY src/Services/Catalog/MicroShop.Catalog.Api/ src/Services/Catalog/MicroShop.Catalog.Api/
RUN dotnet publish src/Services/Catalog/MicroShop.Catalog.Api/MicroShop.Catalog.Api.csproj -c Release -o /app/publish --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MicroShop.Catalog.Api.dll"]
