# HotelSolution (ASP.NET Core 8 Web API)
Готовый стартовый проект: CRUD (Products), EF Core + SQLite, Identity + JWT, DI, Repository, Serilog (консоль/файл), Swagger, простые тесты.

## Быстрый старт
1) Установи .NET 8 SDK.
2) Распакуй архив.
3) В консоли в корне решения выполни:
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project ./Hotel.Api/Hotel.Api.csproj
   ```
4) Открой Swagger: http://localhost:5xxx/swagger (точный порт смотри в логах).

## Миграции БД (SQLite)
```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate -p ./Hotel.Infrastructure/Hotel.Infrastructure.csproj -s ./Hotel.Api/Hotel.Api.csproj
dotnet ef database update -p ./Hotel.Infrastructure/Hotel.Infrastructure.csproj -s ./Hotel.Api/Hotel.Api.csproj
```

## Тесты
```bash
dotnet test
```

## JWT
1) POST /api/account/register
2) POST /api/account/login — скопируй `token` из ответа.
3) Для POST/PUT/DELETE /api/products добавь Bearer Token.

## Переключение на MySQL (без Docker)
1) Установи сервер MySQL.
2) В проекте `Hotel.Infrastructure` добавь пакет:
```bash
dotnet add ./Hotel.Infrastructure package Pomelo.EntityFrameworkCore.MySql
```
3) В `Hotel.Api/Program.cs` замени `UseSqlite` на:
```csharp
var cs = builder.Configuration.GetConnectionString("Default")!;
opt.UseMySql(cs, ServerVersion.AutoDetect(cs));
```
4) В `Hotel.Api/appsettings.json` строка подключения, например:
```json
"Default": "Server=localhost;Database=HotelDB;User=root;Password=yourpassword;Port=3306;"
```
5) Удали старые миграции/БД (если были) и создай заново (команды как выше).

Удачи! Если что-то не стартует — пришли ошибку, помогу поправить.
