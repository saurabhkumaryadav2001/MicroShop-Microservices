FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY src/Gateway/MicroShop.Gateway/MicroShop.Gateway.csproj src/Gateway/MicroShop.Gateway/
RUN dotnet restore src/Gateway/MicroShop.Gateway/MicroShop.Gateway.csproj
COPY src/Gateway/MicroShop.Gateway/ src/Gateway/MicroShop.Gateway/
RUN dotnet publish src/Gateway/MicroShop.Gateway/MicroShop.Gateway.csproj -c Release -o /app/publish --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MicroShop.Gateway.dll"]
