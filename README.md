# TestCleanWPF

WPF приложение .NET 8 с архитектурой MVVM для работы с REST API Petstore.

## Технологии

- .NET 8
- WPF
- MVVM паттерн (Community Toolkit)
- Microsoft.Extensions.DependencyInjection
- REST API (Petstore Swagger)

## Функциональность

- Авторизация и регистрация пользователей
- Отображение данных пользователя
- Управление состоянием авторизации
- Навигация между разделами приложения

## Запуск

```bash
dotnet restore
dotnet build
dotnet run
```

## Структура проекта

- `Models/` - модели данных
- `Views/` - представления (XAML)
- `ViewModels/` - модели представлений
- `Services/` - сервисы для работы с API
- `Common/` - конвертеры и общие компоненты
- `Styles/` - стили и ресурсы

## API

Используется Petstore Swagger API: https://petstore.swagger.io/v2
