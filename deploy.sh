#!/bin/bash

# Скрипт для автоматического развертывания УДача на Railway
# Использование: ./deploy.sh

echo "🚀 Начинаем развертывание УДача на Railway..."

# Проверяем наличие Railway CLI
if ! command -v railway &> /dev/null; then
    echo "❌ Railway CLI не установлен. Устанавливаем..."
    npm install -g @railway/cli
fi

# Переходим в папку проекта
cd WebApp/GardenShop

echo "📁 Переходим в папку проекта: $(pwd)"

# Проверяем авторизацию в Railway
if ! railway whoami &> /dev/null; then
    echo "🔐 Требуется авторизация в Railway..."
    railway login
fi

# Инициализируем проект Railway (если еще не инициализирован)
if [ ! -f ".railway/project.json" ]; then
    echo "🆕 Инициализируем новый проект Railway..."
    railway init
fi

# Добавляем PostgreSQL базу данных
echo "🗄️ Добавляем PostgreSQL базу данных..."
railway add postgresql

# Устанавливаем переменные окружения
echo "⚙️ Настраиваем переменные окружения..."
railway variables set ASPNETCORE_ENVIRONMENT=Production
railway variables set JWT__KEY="SuperSecureKey123!@#\$%^&*()_+QWERTYUIOP{}ASDFGHJKL:ZXCVBNM<>?RailwayProduction"
railway variables set JWT__ISSUER=УДача
railway variables set JWT__AUDIENCE=UdachaApi

# Опционально: настройки email
read -p "📧 Хотите настроить email? (y/n): " -n 1 -r
echo
if [[ $REPLY =~ ^[Yy]$ ]]; then
    read -p "Введите email для отправки: " email
    read -p "Введите пароль приложения: " password
    railway variables set Email__Username="$email"
    railway variables set Email__Password="$password"
    railway variables set Email__AdminEmail="$email"
fi

# Развертываем приложение
echo "🚀 Развертываем приложение..."
railway up

# Получаем URL приложения
echo "🌐 Получаем URL приложения..."
app_url=$(railway domain)

echo "✅ Развертывание завершено!"
echo "🔗 URL вашего приложения: $app_url"
echo "📊 Панель управления: https://railway.app/dashboard"
echo "📝 Логи: railway logs"

# Обновляем мобильное приложение
echo "📱 Обновляем URL API в мобильном приложении..."
cd ../../MobileApp/garden_shop_mobile

# Создаем резервную копию
cp lib/services/api_service.dart lib/services/api_service.dart.backup

# Обновляем URL
sed -i "s|https://your-app-name.railway.app/api|$app_url/api|g" lib/services/api_service.dart

echo "✅ Мобильное приложение обновлено!"
echo "📱 Теперь можете собрать мобильное приложение с новым API URL"

echo ""
echo "🎉 Развертывание завершено успешно!"
echo "📋 Следующие шаги:"
echo "   1. Проверьте работу веб-сайта: $app_url"
echo "   2. Проверьте API документацию: $app_url/swagger"
echo "   3. Соберите мобильное приложение: flutter build apk --release"
echo "   4. Для iOS: flutter build ios --release"
