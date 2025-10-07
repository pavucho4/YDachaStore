# Railway CLI Configuration

## Установка Railway CLI

```bash
# Через npm
npm install -g @railway/cli

# Через yarn
yarn global add @railway/cli

# Через curl (Linux/macOS)
curl -fsSL https://railway.app/install.sh | sh
```

## Основные команды

```bash
# Вход в систему
railway login

# Создание нового проекта
railway init

# Добавление базы данных PostgreSQL
railway add postgresql

# Просмотр переменных окружения
railway variables

# Установка переменных окружения
railway variables set KEY=value

# Развертывание
railway up

# Просмотр логов
railway logs

# Подключение к базе данных
railway connect postgresql
```

## Переменные окружения для Railway

```bash
# Основные настройки
railway variables set ASPNETCORE_ENVIRONMENT=Production
railway variables set JWT__KEY=your-super-secret-jwt-key-here
railway variables set JWT__ISSUER=УДача
railway variables set JWT__AUDIENCE=UdachaApi

# Email настройки (опционально)
railway variables set Email__Username=your-email@gmail.com
railway variables set Email__Password=your-app-password
railway variables set Email__AdminEmail=admin@example.com
```

## Структура проекта для Railway

```
WebApp/GardenShop/
├── railway.json          # Конфигурация Railway
├── nixpacks.toml         # Настройки сборки
├── appsettings.Production.json  # Продакшен настройки
├── Program.cs            # Основной файл приложения
├── GardenShop.csproj    # Файл проекта
└── ...                   # Остальные файлы проекта
```
