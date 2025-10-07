# PowerShell скрипт для автоматического развертывания УДача на Railway
# Использование: .\deploy.ps1

Write-Host "🚀 Начинаем развертывание УДача на Railway..." -ForegroundColor Green

# Проверяем наличие Railway CLI
try {
    railway --version | Out-Null
    Write-Host "✅ Railway CLI уже установлен" -ForegroundColor Green
} catch {
    Write-Host "❌ Railway CLI не установлен. Устанавливаем..." -ForegroundColor Yellow
    npm install -g @railway/cli
}

# Переходим в папку проекта
Set-Location "WebApp\GardenShop"
Write-Host "📁 Переходим в папку проекта: $(Get-Location)" -ForegroundColor Blue

# Проверяем авторизацию в Railway
try {
    railway whoami | Out-Null
    Write-Host "✅ Авторизованы в Railway" -ForegroundColor Green
} catch {
    Write-Host "🔐 Требуется авторизация в Railway..." -ForegroundColor Yellow
    railway login
}

# Инициализируем проект Railway (если еще не инициализирован)
if (-not (Test-Path ".railway\project.json")) {
    Write-Host "🆕 Инициализируем новый проект Railway..." -ForegroundColor Blue
    railway init
}

# Добавляем PostgreSQL базу данных
Write-Host "🗄️ Добавляем PostgreSQL базу данных..." -ForegroundColor Blue
railway add postgresql

# Устанавливаем переменные окружения
Write-Host "⚙️ Настраиваем переменные окружения..." -ForegroundColor Blue
railway variables set ASPNETCORE_ENVIRONMENT=Production
railway variables set JWT__KEY="SuperSecureKey123!@#`$%^&*()_+QWERTYUIOP{}ASDFGHJKL:ZXCVBNM<>?RailwayProduction"
railway variables set JWT__ISSUER=УДача
railway variables set JWT__AUDIENCE=UdachaApi

# Опционально: настройки email
$emailChoice = Read-Host "📧 Хотите настроить email? (y/n)"
if ($emailChoice -eq "y" -or $emailChoice -eq "Y") {
    $email = Read-Host "Введите email для отправки"
    $password = Read-Host "Введите пароль приложения" -AsSecureString
    $passwordPlain = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($password))
    
    railway variables set Email__Username="$email"
    railway variables set Email__Password="$passwordPlain"
    railway variables set Email__AdminEmail="$email"
}

# Развертываем приложение
Write-Host "🚀 Развертываем приложение..." -ForegroundColor Blue
railway up

# Получаем URL приложения
Write-Host "🌐 Получаем URL приложения..." -ForegroundColor Blue
$appUrl = railway domain

Write-Host "✅ Развертывание завершено!" -ForegroundColor Green
Write-Host "🔗 URL вашего приложения: $appUrl" -ForegroundColor Cyan
Write-Host "📊 Панель управления: https://railway.app/dashboard" -ForegroundColor Cyan
Write-Host "📝 Логи: railway logs" -ForegroundColor Cyan

# Обновляем мобильное приложение
Write-Host "📱 Обновляем URL API в мобильном приложении..." -ForegroundColor Blue
Set-Location "..\..\MobileApp\garden_shop_mobile"

# Создаем резервную копию
Copy-Item "lib\services\api_service.dart" "lib\services\api_service.dart.backup"

# Обновляем URL
$apiServiceContent = Get-Content "lib\services\api_service.dart" -Raw
$apiServiceContent = $apiServiceContent -replace "https://your-app-name\.railway\.app/api", "$appUrl/api"
Set-Content "lib\services\api_service.dart" $apiServiceContent

Write-Host "✅ Мобильное приложение обновлено!" -ForegroundColor Green
Write-Host "📱 Теперь можете собрать мобильное приложение с новым API URL" -ForegroundColor Cyan

Write-Host ""
Write-Host "🎉 Развертывание завершено успешно!" -ForegroundColor Green
Write-Host "📋 Следующие шаги:" -ForegroundColor Yellow
Write-Host "   1. Проверьте работу веб-сайта: $appUrl" -ForegroundColor White
Write-Host "   2. Проверьте API документацию: $appUrl/swagger" -ForegroundColor White
Write-Host "   3. Соберите мобильное приложение: flutter build apk --release" -ForegroundColor White
Write-Host "   4. Для iOS: flutter build ios --release" -ForegroundColor White
