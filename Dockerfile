FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/EquipmentMaintenanceApi.Api/*.csproj ./EquipmentMaintenanceApi.Api/
RUN dotnet restore ./EquipmentMaintenanceApi.Api/EquipmentMaintenanceApi.Api.csproj
COPY src/EquipmentMaintenanceApi.Api/. ./EquipmentMaintenanceApi.Api/
WORKDIR /src/EquipmentMaintenanceApi.Api
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "EquipmentMaintenanceApi.Api.dll"]
