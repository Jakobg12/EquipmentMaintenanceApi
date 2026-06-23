# Equipment Maintenance API

REST API для учёта оборудования и заявок на техобслуживание и ремонт (ТОРО).
Pet-проект, основанный на реальной задаче с интеграцией Bitrix24 и хранилищем заявок.

## Стек

- ASP.NET Core 10 Web API (controllers)
- Entity Framework Core (SQLite для разработки, легко переключить на MS SQL Server)
- Swagger/OpenAPI
- Docker

## Возможности

- CRUD по оборудованию (`/api/equipment`)
- Создание и отслеживание заявок на обслуживание (`/api/maintenance-requests`)
- Фильтрация заявок по статусу, смена статуса и назначение исполнителя
- Приоритеты заявок (Low / Normal / High / Critical)

## Запуск

```bash
cd src/EquipmentMaintenanceApi.Api
dotnet ef database update
dotnet run
```

Swagger/OpenAPI доступен в режиме Development по `/openapi/v1.json`.

## Запуск в Docker

```bash
docker build -t equipment-maintenance-api .
docker run -p 8080:8080 equipment-maintenance-api
```

## Структура

```
src/EquipmentMaintenanceApi.Api/
  Controllers/   - EquipmentController, MaintenanceRequestsController
  Models/        - Equipment, MaintenanceRequest
  DTOs/          - запросы и ответы API
  Data/          - AppDbContext, миграции EF Core
```
