# 🚀 Полная инструкция по развертыванию УДача на Railway

## ✅ Что уже подготовлено

Я подготовил весь проект для развертывания на [Railway](https://railway.app). Вот что было сделано:

### 📁 Созданные файлы:
- `railway.json` - Конфигурация Railway
- `nixpacks.toml` - Настройки сборки
- `appsettings.Production.json` - Продакшен конфигурация
- `.gitignore` - Исключения для Git
- `README.md` - Документация проекта
- `RAILWAY_SETUP.md` - Инструкции по Railway CLI
- `DATABASE_SETUP.md` - Настройка базы данных
- `deploy.sh` - Скрипт автоматического развертывания (Linux/macOS)
- `deploy.ps1` - Скрипт автоматического развертывания (Windows)

### 🔧 Обновленные файлы:
- `Program.cs` - Добавлена поддержка Railway портов и PostgreSQL URL
- `api_service.dart` - Автоматическое определение API URL для продакшена

## 🎯 Быстрое развертывание (3 шага)

### Шаг 1: Подготовка репозитория
```bash
# Клонируйте ваш проект (если еще не клонирован)
git clone <your-repo-url>
cd kursach2

# Добавьте все файлы в Git
git add .
git commit -m "Подготовка для Railway развертывания"
git push origin main
```

### Шаг 2: Развертывание на Railway

**Вариант A: Через веб-интерфейс (Рекомендуется)**
1. Перейдите на [Railway](https://railway.app)
2. Нажмите "Deploy from GitHub Repo"
3. Выберите ваш репозиторий
4. Выберите папку `WebApp/GardenShop`
5. Railway автоматически определит .NET проект
6. Добавьте PostgreSQL базу данных в настройках проекта

**Вариант B: Через скрипт (Windows)**
```powershell
# Запустите PowerShell от имени администратора
.\deploy.ps1
```

**Вариант C: Через скрипт (Linux/macOS)**
```bash
# Сделайте скрипт исполняемым
chmod +x deploy.sh
./deploy.sh
```

### Шаг 3: Настройка переменных окружения

В Railway Dashboard → Variables добавьте:
```
ASPNETCORE_ENVIRONMENT=Production
JWT__KEY=SuperSecureKey123!@#$%^&*()_+QWERTYUIOP{}ASDFGHJKL:ZXCVBNM<>?RailwayProduction
JWT__ISSUER=GardenShop
JWT__AUDIENCE=GardenShopApi
```

## 📱 Настройка мобильного приложения

После развертывания получите URL вашего приложения из Railway Dashboard и обновите мобильное приложение:

```dart
// В MobileApp/garden_shop_mobile/lib/services/api_service.dart
static const String productionBaseUrl = 'https://YOUR-APP-NAME.railway.app/api';
```

## 🔍 Проверка развертывания

1. **Веб-сайт**: `https://your-app-name.railway.app`
2. **API документация**: `https://your-app-name.railway.app/swagger`
3. **База данных**: Автоматически создается и применяются миграции

## 🛠️ Дополнительные настройки

### Настройка домена
1. В Railway Dashboard → Settings → Domains
2. Добавьте ваш домен
3. Настройте DNS записи

### Настройка email
```bash
railway variables set Email__Username=your-email@gmail.com
railway variables set Email__Password=your-app-password
railway variables set Email__AdminEmail=admin@example.com
```

### Мониторинг
- **Логи**: Railway Dashboard → Deployments → Logs
- **Метрики**: Railway Dashboard → Metrics
- **База данных**: Railway Dashboard → PostgreSQL → Connect

## 🚨 Устранение проблем

### Приложение не запускается
1. Проверьте логи в Railway Dashboard
2. Убедитесь в правильности переменных окружения
3. Проверьте подключение к базе данных

### Ошибки базы данных
1. Убедитесь, что PostgreSQL добавлен в проект
2. Проверьте переменную `DATABASE_URL`
3. Проверьте логи базы данных

### API недоступен с мобильного приложения
1. Обновите URL в `api_service.dart`
2. Проверьте CORS настройки
3. Убедитесь в доступности HTTPS

## 📊 Мониторинг и аналитика

Railway предоставляет встроенные инструменты:
- **Логи в реальном времени**
- **Метрики производительности**
- **Мониторинг базы данных**
- **Алерты и уведомления**

## 💰 Стоимость

Railway предлагает:
- **Бесплатный план**: $5 кредитов в месяц
- **Pro план**: $20/месяц
- **PostgreSQL**: Включен в бесплатный план

## 🎉 Готово!

Ваш проект УДача теперь развернут на Railway и готов к использованию!

### Следующие шаги:
1. ✅ Проверьте работу веб-сайта
2. ✅ Протестируйте API
3. ✅ Соберите мобильное приложение
4. ✅ Настройте мониторинг
5. ✅ Добавьте пользовательский домен (опционально)

**Ссылки:**
- [Railway Dashboard](https://railway.app/dashboard)
- [Railway Documentation](https://docs.railway.app)
- [Railway Discord](https://discord.gg/railway)
