# LibraryApi 
Учебный проект по дисциплине «Web-разработка». 
Представляет собой веб-приложение «Электронная библиотека», состоящее из REST API (бэкенд) и пользовательского интерфейса (фронтенд).

## Используемый стек
- **Бэкенд:** C# / ASP.NET Core Web API (.NET 10)
- **База данных:** SQLite
- **ORM:** Entity Framework Core
- **Фронтенд:** HTML, CSS, JavaScript (Fetch API)
- **Документация:** Swagger (Swashbuckle)

## Зависимости
Для работы проекта необходим установленный [.NET 10 SDK](https://dotnet.microsoft.com/download).
Все сторонние библиотеки (Entity Framework Core, Swashbuckle, DotNetEnv) подтягиваются автоматически через NuGet при сборке проекта.

## Настройка и запуск
1. Склонируйте репозиторий:
   ```bash
   git clone https://github.com/AnastasiaLime5/LibraryApi.git
   cd LibraryApi
Создайте файл .env в корневой папке проекта (рядом с Program.cs).
Добавьте в него строку подключения к базе данных: ConnectionStrings__DEFAULT_CONNECTION=Data Source=library.db
(Примечание: файл .env добавлен в .gitignore, поэтому его нет в репозитории в целях безопасности).

Восстановите зависимости: dotnet restore

Примените миграции для создания базы данных: dotnet ef database update

Запустите приложение: dotnet run