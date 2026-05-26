# Gostify

Веб-сервис для проверки библиографических ссылок на соответствие стандартам ГОСТ.

## Описание

**Gostify** — это REST API-сервис, предназначенный для автоматической валидации библиографических ссылок по требованиям российских государственных стандартов. Основная задача сервиса — помочь авторам научных работ, редакторам и издательствам быстро проверить правильность оформления библиографических записей.

Сервис принимает на вход текст библиографической ссылки или PDF-файл, анализирует каждый элемент записи (авторов, название, издательство, год выпуска, номер тома, страницы и др.) и сравнивает их с заданными правилами валидации. В результате пользователь получает отчёт, показывающий, какие элементы записаны корректно, а какие требуют исправления.

Поддерживаемые стандарты:
- **ГОСТ Р 7.0.5-2008** — Библиографическая ссылка. Общие требования и правила составления

Поддерживаемые типы библиографических объектов:
- Статьи из журналов и сборников
- Книги и монографии
- Веб-ресурсы

## Функциональные возможности

1. **Валидация текста** — отправьте текст библиографической сроки и получите результат проверки
2. **Валидация PDF** — загрузите PDF-файл, сервис извлечёт текст и выполнит проверку
3. **Процент валидности** — сервис рассчитывает долю корректных элементов в общем количестве
4. **Детальные ошибки** — для каждого некорректного элемента возвращается описание ошибки
5. **Swagger документация** — интерактивная документация API с примерами запросов

## Технологический стек

| Компонент | Технология |
|-----------|------------|
| Платформа | .NET 9 / ASP.NET Core |
| Веб-фреймворк | ASP.NET Core Web API |
| База данных | PostgreSQL 16 |
| ORM | Entity Framework Core 9 |
| PDF-парсинг | iText 7 |
| Маппинг | AutoMapper |
| Документация API | Swagger / OpenAPI |
| Контейнеризация | Docker, Docker Compose |
| Архитектура | Clean Architecture, DDD |

## Архитектура решения

Проект построен на принципах чистой архитектуры (Clean Architecture) и разделён на несколько слоёв:

```
Gostify.sln
├── ProcessorHost/                    # Слой приложения (Presentation)
│   ├── Controllers/                  # REST-контроллеры
│   ├── Pages/                        # Razor Pages (UI)
│   ├── Dto/                          # Data Transfer Objects
│   ├── Profile/                      # Профили маппинга
│   └── Extensions/                   # Расширения DI
│
├── Gostify.Domain/                   # Доменный слой (Domain)
│   ├── Model/                        # Доменные модели
│   ├── Service/                      # Бизнес-логика
│   │   └── ObjectTypeClassifier/     # Классификатор типов элементов
│   └── Repository/                   # Интерфейсы репозиториев
│
├── Gostify.Infrastructure.PostgreSql/# Слой инфраструктуры (Infrastructure)
│   ├── Entity/                       # Сущности БД
│   ├── Mappings/                     # Конфигурации EF
│   ├── Migrations/                   # Миграции БД
│   ├── Repository/                   # Реализации репозиториев
│   ├── Profile/                      # Маппинг сущностей
│   └── Defaults/                     # Значения по умолчанию
│
├── Gostify.Common.Contracts/         # Общие контракты
│   └── BibliographyObjectType.cs     # Перечисления
│
└── Gostify.Common.Utils/             # Утилиты
    ├── Guard/                        # Паттерн Guard
    └── Pdf/                          # Утилиты для PDF
```

### Слои приложения

**ProcessorHost (Слой представления)**
Это веб-приложение ASP.NET Core, которое предоставляет REST API для взаимодействия с сервисом. Содержит контроллеры, обрабатывающие входящие HTTP-запросы, DTO для передачи данных и конфигурации Swagger.

**Gostify.Domain (Доменный слой)**
Ядро бизнес-логики приложения. Содержит модели предметной области (GostifyTask, GostifyResult, ValidationRuleModel), интерфейсы сервисов и репозиториев, а также реализацию основного сервиса валидации GostifyService.

**Gostify.Infrastructure.PostgreSql (Слой инфраструктуры)**
Реализует доступ к данным PostgreSQL с использованием Entity Framework Core. Содержит сущности базы данных, маппинги, миграции и реализации репозиториев.

**Gostify.Common.Contracts (Общие контракты)**
Общие типы данных, перечисления и контракты, используемые во всех слоях приложения.

**Gostify.Common.Utils (Утилиты)**
Вспомогательные классы и утилиты: паттерн Guard для валидации аргументов, утилиты для извлечения текста из PDF.

## API эндпоинты

### 1. Валидация текста библиографической ссылки

Проверка текстовой библиографической ссылки на соответствие ГОСТ.

**Endpoint:**

```http
POST /bibliography/validate
Content-Type: application/json
```

**Request body:**

```json
{
  "gostType": "ГОСТ Р 7.0.5-2008",
  "payload": "Иванов И.И. Название книги. — М.: Издательство, 2020. — 150 с."
}
```

| Параметр | Тип | Обязательный | Описание |
|----------|-----|--------------|----------|
| gostType | string | Да | Тип стандарта (текущее значение: "ГОСТ Р 7.0.5-2008") |
| payload | string | Да | Текст библиографической ссылки для валидации |

**Response:**

```json
{
  "isValid": true,
  "validPercentage": 100,
  "errors": {}
}
```

| Поле | Тип | Описание |
|------|-----|----------|
| isValid | bool | Флаг, указывающий прошла ли ссылка валидацию |
| validPercentage | int | Процент корректных элементов (0-100) |
| errors | object | Словарь ошибок: ключ — элемент с ошибкой, значение — описание ошибки |

**Пример с ошибками:**

```json
{
  "isValid": false,
  "validPercentage": 50,
  "errors": {
    "2020": "Год издания указан некорректно",
    "М.: Издательство": "Формат издательства не соответствует ГОСТ"
  }
}
```

### 2. Валидация PDF-файла

Извлечение текста из PDF-файла и его валидация.

**Endpoint:**

```http
POST /bibliography/pdf
Content-Type: multipart/form-data
```

**Request:**

| Параметр | Тип | Обязательный | Описание |
|----------|-----|--------------|----------|
| file | file | Да | PDF-файл для валидации |

**Response:** Аналогичен ответу первого эндпоинта.

### Swagger UI

Документация API доступна по адресу: `http://localhost:8080/swagger`

## Запуск

### Предварительные требования

- .NET 9 SDK
- Docker и Docker Compose (для запуска в контейнерах)
- PostgreSQL 16 (при локальном запуске без Docker)

### Docker Compose (рекомендуемый способ)

1. Клонируйте репозиторий
2. Запустите сборку и запуск контейнеров:

```bash
docker compose up --build
```

3. Сервис будет доступен по адресу: `http://localhost:8080`
4. Документация Swagger: `http://localhost:8080/swagger`

Контейнеры:
- `processorhost` — веб-сервис Gostify (порт 8080)
- `postgres` — база данных PostgreSQL (порт 5432)

### Локальная разработка

1. Установите .NET 9 SDK
2. Настройте подключение к PostgreSQL в файле `ProcessorHost/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=mydatabase;Username=myuser;Password=mypassword"
  }
}
```

3. Восстановите зависимости и запустите проект:

```bash
dotnet restore
dotnet run --project ProcessorHost
```

4. При первом запуске автоматически применяются миграции базы данных

### Сборка Docker-образа

```bash
docker build -t gostify -f ProcessorHost/Dockerfile .
```

## Конфигурация

### Основные настройки

Настройки приложения находятся в файле `ProcessorHost/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=gostify;Username=postgres;Password=postgres"
  }
}
```

### Переменные окружения

При запуске в Docker используйте переменные окружения для конфигурации:

- `ASPNETCORE_ENVIRONMENT` — окружение (Development, Production, Docker)
- Строка подключения к БД через переменную `ConnectionStrings__DefaultConnection`

## Структура базы данных

### Таблица ValidationRules

Хранит правила валидации для каждого типа ГОСТ и элемента библиографической записи.

| Колонка | Тип | Описание |
|---------|-----|----------|
| Id | uuid | Уникальный идентификатор |
| GostType | varchar(100) | Тип стандарта |
| TokenType | varchar(50) | Тип элемента (автор, название, год и т.д.) |
| RulePattern | text | Регулярное выражение для проверки |
| ErrorMessage | text | Сообщение об ошибке при несоответствии |
| CreatedAt | timestamp | Дата создания записи |
| UpdatedAt | timestamp | Дата последнего обновления |

## Примеры использования

### Пример валидной библиографической ссылки (книга)

```
Иванов И.И., Петров А.С. Название книги. — М.: Издательство, 2020. — 150 с.
```

### Пример валидной библиографической ссылки (статья)

```
Сидоров В.Н. Название статьи // Название журнала. — 2020. — Т. 15, № 3. — С. 45-50.
```

### Пример валидной библиографической ссылки (веб-ресурс)

```
Название сайта. — URL: https://example.com (дата обращения: 01.01.2024)
```

## Разработка

### Создание миграции

```bash
dotnet ef migrations add <MigrationName> --project Gostify.Infrastructure.PostgreSql --startup-project ProcessorHost
```

### Применение миграций

```bash
dotnet ef database update --project Gostify.Infrastructure.PostgreSql --startup-project ProcessorHost
```

## Зависимости

### Основные NuGet-пакеты

- `Microsoft.AspNetCore.Mvc.Razor` — Razor Pages
- `Microsoft.AspNetCore.OpenApi` — OpenAPI
- `Microsoft.EntityFrameworkCore` — Entity Framework Core
- `Microsoft.EntityFrameworkCore.Design` — Инструменты EF для разработки
- `AutoMapper` — Объектное маппинг
- `itext7` — Работа с PDF-файлами
- `Swashbuckle.AspNetCore` — Swagger UI
- `Swashbuckle.AspNetCore.Filters` — Расширения Swagger

## Лицензия

MIT License