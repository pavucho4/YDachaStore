# УДача - Интернет-магазин садовых товаров

Полнофункциональный e-commerce проект с веб-приложением на ASP.NET Core и мобильным приложением на Flutter.

## 🏗️ Архитектура проекта

- **Backend**: ASP.NET Core 8.0 с Entity Framework Core
- **База данных**: PostgreSQL
- **Frontend**: Razor Pages с Bootstrap
- **Mobile**: Flutter приложение для Android и iOS
- **API**: RESTful API с JWT аутентификацией
- **Развертывание**: Railway

## 🚀 Быстрый старт

### Локальная разработка

1. **Клонируйте репозиторий:**
   ```bash
   git clone <your-repo-url>
   cd kursach2
   ```

2. **Настройте PostgreSQL:**
   ```sql
   CREATE DATABASE udacha;
   ```

3. **Запустите веб-приложение:**
   ```bash
   cd WebApp/GardenShop
   dotnet restore
   dotnet ef database update
   dotnet run
   ```

4. **Запустите мобильное приложение:**
   ```bash
   cd MobileApp/garden_shop_mobile
   flutter pub get
   flutter run
   ```

## ☁️ Развертывание на Railway

### Автоматическое развертывание

1. **Подключите GitHub к Railway:**
   - Войдите на [Railway](https://railway.app)
   - Нажмите "Deploy from GitHub Repo"
   - Выберите ваш репозиторий

2. **Настройте проект:**
   - Railway автоматически определит .NET проект
   - Добавьте PostgreSQL базу данных
   - Настройте переменные окружения

3. **Переменные окружения:**
   ```
   ASPNETCORE_ENVIRONMENT=Production
   DATABASE_URL=<автоматически от Railway PostgreSQL>
   JWT__KEY=your-super-secret-jwt-key-here
   JWT__ISSUER=GardenShop
   JWT__AUDIENCE=GardenShopApi
   ```

### Ручное развертывание

1. **Установите Railway CLI:**
   ```bash
   npm install -g @railway/cli
   ```

2. **Войдите в Railway:**
   ```bash
   railway login
   ```

3. **Создайте проект:**
   ```bash
   cd WebApp/GardenShop
   railway init
   ```

4. **Добавьте PostgreSQL:**
   ```bash
   railway add postgresql
   ```

5. **Разверните:**
   ```bash
   railway up
   ```

## 📱 Мобильное приложение

### Android

1. **Обновите API URL:**
   ```dart
   // В lib/services/api_service.dart
   static const String baseUrl = 'https://your-railway-app.railway.app/api';
   ```

2. **Соберите APK:**
   ```bash
   flutter build apk --release
   ```

### iOS

1. **Настройте Bundle ID в Xcode**
2. **Соберите для iOS:**
   ```bash
   flutter build ios --release
   ```
3. **Загрузите в TestFlight через Xcode**

## 🔧 Конфигурация

### Переменные окружения

| Переменная | Описание | Пример |
|------------|----------|---------|
| `DATABASE_URL` | Строка подключения к PostgreSQL | `postgres://user:pass@host:port/db` |
| `JWT__KEY` | Секретный ключ для JWT | `your-secret-key` |
| `JWT__ISSUER` | Издатель JWT токенов | `УДача` |
| `JWT__AUDIENCE` | Аудитория JWT токенов | `UdachaApi` |
| `ASPNETCORE_ENVIRONMENT` | Окружение приложения | `Production` |

### База данных

Проект использует Entity Framework Core с автоматическими миграциями. При первом запуске база данных создается автоматически.

## 📊 API Endpoints

- `GET /api/products` - Список товаров
- `GET /api/categories` - Список категорий
- `POST /api/auth/login` - Авторизация
- `POST /api/auth/register` - Регистрация
- `GET /api/cart` - Корзина пользователя
- `POST /api/orders` - Создание заказа

Полная документация API доступна по адресу `/swagger` в режиме разработки.

## 🛠️ Разработка

### Структура проекта

```
kursach2/
├── WebApp/
│   └── GardenShop/          # ASP.NET Core приложение
│       ├── Controllers/     # Контроллеры MVC
│       ├── Models/         # Модели данных
│       ├── Views/          # Razor представления
│       ├── Data/           # Entity Framework контекст
│       └── Services/       # Бизнес-логика
└── MobileApp/
    └── udacha_mobile/     # Flutter приложение
        ├── lib/
        │   ├── models/     # Модели данных
        │   ├── screens/    # Экраны приложения
        │   └── services/   # API сервисы
        ├── android/        # Android конфигурация
        └── ios/           # iOS конфигурация
```

### Технологии

- **Backend**: ASP.NET Core 8.0, Entity Framework Core, PostgreSQL
- **Frontend**: Razor Pages, Bootstrap 5, jQuery
- **Mobile**: Flutter 3.2+, Dart
- **Authentication**: ASP.NET Identity, JWT
- **Deployment**: Railway, Docker

## 📝 Лицензия

Этот проект создан в учебных целях.

## 🤝 Поддержка

При возникновении проблем:
1. Проверьте логи в Railway Dashboard
2. Убедитесь в правильности переменных окружения
3. Проверьте подключение к базе данных
4. Убедитесь в доступности API с мобильного устройства
