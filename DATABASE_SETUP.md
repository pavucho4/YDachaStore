# Настройка базы данных для УДача

## Локальная разработка

### 1. Установка PostgreSQL

**Windows:**
```bash
# Через Chocolatey
choco install postgresql

# Или скачайте с https://www.postgresql.org/download/windows/
```

**macOS:**
```bash
# Через Homebrew
brew install postgresql
brew services start postgresql
```

**Linux (Ubuntu/Debian):**
```bash
sudo apt update
sudo apt install postgresql postgresql-contrib
sudo systemctl start postgresql
sudo systemctl enable postgresql
```

### 2. Создание базы данных

```sql
-- Подключитесь к PostgreSQL
psql -U postgres

-- Создайте базу данных
CREATE DATABASE udacha;

-- Создайте пользователя (опционально)
CREATE USER garden_user WITH PASSWORD '2365';
GRANT ALL PRIVILEGES ON DATABASE udacha TO garden_user;

-- Выйдите из psql
\q
```

### 3. Обновление строки подключения

В файле `WebApp/GardenShop/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=udacha;Username=postgres;Password=2365"
  }
}
```

## Railway продакшен

### Автоматическая настройка

Railway автоматически создает PostgreSQL базу данных и предоставляет переменную окружения `DATABASE_URL`.

### Ручная настройка

1. **Добавьте PostgreSQL в Railway:**
   ```bash
   railway add postgresql
   ```

2. **Получите строку подключения:**
   ```bash
   railway variables
   ```

3. **Строка подключения будет выглядеть так:**
   ```
   postgresql://postgres:password@host:port/database
   ```

### Миграции базы данных

Приложение автоматически применяет миграции при запуске:

```csharp
// В Program.cs
if (context.Database.GetPendingMigrations().Any())
{
    context.Database.Migrate();
}
```

## Структура базы данных

### Основные таблицы

- **AspNetUsers** - Пользователи системы
- **AspNetRoles** - Роли пользователей
- **Categories** - Категории товаров
- **Products** - Товары
- **CartItems** - Элементы корзины
- **Orders** - Заказы
- **OrderItems** - Элементы заказов
- **WishlistItems** - Список желаний
- **Reviews** - Отзывы о товарах

### Связи

- Пользователь → Заказы (1:М)
- Пользователь → Корзина (1:М)
- Пользователь → Список желаний (1:М)
- Категория → Товары (1:М)
- Товар → Отзывы (1:М)
- Заказ → Элементы заказа (1:М)

## Резервное копирование

### Локальная база данных

```bash
# Создание резервной копии
pg_dump -U postgres garden_shop > backup.sql

# Восстановление из резервной копии
psql -U postgres udacha < backup.sql
```

### Railway база данных

```bash
# Подключение к Railway PostgreSQL
railway connect postgresql

# Создание резервной копии
pg_dump $DATABASE_URL > railway_backup.sql
```

## Мониторинг

### Локальная разработка

```sql
-- Подключение к базе данных
psql -U postgres garden_shop

-- Просмотр таблиц
\dt

-- Просмотр структуры таблицы
\d table_name

-- Просмотр данных
SELECT * FROM table_name LIMIT 10;
```

### Railway продакшен

```bash
# Подключение к Railway PostgreSQL
railway connect postgresql

# Просмотр логов базы данных
railway logs postgresql
```

## Устранение проблем

### Ошибки подключения

1. **Проверьте статус PostgreSQL:**
   ```bash
   # Windows
   net start postgresql-x64-13
   
   # macOS
   brew services list | grep postgresql
   
   # Linux
   sudo systemctl status postgresql
   ```

2. **Проверьте строку подключения:**
   - Убедитесь в правильности хоста, порта, имени базы данных
   - Проверьте учетные данные пользователя

3. **Проверьте права доступа:**
   ```sql
   GRANT ALL PRIVILEGES ON DATABASE garden_shop TO your_user;
   ```

### Ошибки миграций

1. **Сброс миграций:**
   ```bash
   dotnet ef database drop
   dotnet ef database update
   ```

2. **Создание новой миграции:**
   ```bash
   dotnet ef migrations add MigrationName
   dotnet ef database update
   ```

### Производительность

1. **Индексы:**
   ```sql
   -- Создание индекса
   CREATE INDEX idx_products_category ON Products(CategoryId);
   CREATE INDEX idx_orders_user ON Orders(UserId);
   ```

2. **Мониторинг запросов:**
   ```sql
   -- Включение логирования медленных запросов
   ALTER SYSTEM SET log_min_duration_statement = 1000;
   SELECT pg_reload_conf();
   ```
