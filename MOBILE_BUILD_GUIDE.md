# 📱 Инструкция по сборке мобильного приложения УДача

## 🎯 Обновление API URL

После развертывания веб-приложения на Railway, обновите URL API в мобильном приложении:

### 1. Получите URL вашего Railway приложения
```bash
# Если используете Railway CLI
railway domain

# Или посмотрите в Railway Dashboard
```

### 2. Обновите файл api_service.dart
```dart
// В MobileApp/garden_shop_mobile/lib/services/api_service.dart
static const String productionBaseUrl = 'https://YOUR-APP-NAME.railway.app/api';
```

## 🤖 Сборка для Android

### Предварительные требования
- Flutter SDK 3.2.0+
- Android Studio
- Android SDK

### Сборка APK
```bash
cd MobileApp/garden_shop_mobile

# Очистите проект
flutter clean

# Восстановите зависимости
flutter pub get

# Соберите APK для релиза
flutter build apk --release

# APK будет создан в build/app/outputs/flutter-apk/app-release.apk
```

### Сборка App Bundle (для Google Play)
```bash
# Соберите App Bundle
flutter build appbundle --release

# App Bundle будет создан в build/app/outputs/bundle/release/app-release.aab
```

### Подписание APK (опционально)
```bash
# Создайте keystore
keytool -genkey -v -keystore ~/upload-keystore.jks -keyalg RSA -keysize 2048 -validity 10000 -alias upload

# Настройте подписание в android/app/build.gradle
```

## 🍎 Сборка для iOS

### Предварительные требования
- macOS с Xcode
- Apple Developer Account ($99/год)
- Flutter SDK на macOS

### Настройка проекта
1. **Откройте проект в Xcode:**
   ```bash
   cd MobileApp/garden_shop_mobile
   open ios/Runner.xcworkspace
   ```

2. **Настройте Bundle Identifier:**
   - Выберите Runner в навигаторе
   - В разделе "Signing & Capabilities"
   - Измените Bundle Identifier на уникальный (например: `com.yourcompany.gardenshop`)

3. **Настройте подписание:**
   - Выберите вашу команду разработчика
   - Включите "Automatically manage signing"

### Сборка для iOS
```bash
cd MobileApp/garden_shop_mobile

# Очистите проект
flutter clean

# Восстановите зависимости
flutter pub get

# Соберите для iOS
flutter build ios --release
```

### Архивация и загрузка в TestFlight
1. **В Xcode:**
   - Выберите "Any iOS Device" в качестве цели
   - Product → Archive
   - Дождитесь завершения архивации

2. **Загрузка в App Store Connect:**
   - В окне Organizer выберите ваш архив
   - Нажмите "Distribute App"
   - Выберите "App Store Connect"
   - Следуйте инструкциям мастера

## 🔧 Автоматизация сборки

### Скрипт для Android
```bash
#!/bin/bash
# build_android.sh

echo "🤖 Собираем Android приложение..."

cd MobileApp/garden_shop_mobile

# Обновляем зависимости
flutter pub get

# Собираем APK
flutter build apk --release

echo "✅ APK собран: build/app/outputs/flutter-apk/app-release.apk"

# Собираем App Bundle
flutter build appbundle --release

echo "✅ App Bundle собран: build/app/outputs/bundle/release/app-release.aab"
```

### Скрипт для iOS
```bash
#!/bin/bash
# build_ios.sh

echo "🍎 Собираем iOS приложение..."

cd MobileApp/garden_shop_mobile

# Обновляем зависимости
flutter pub get

# Собираем для iOS
flutter build ios --release

echo "✅ iOS приложение собрано"
echo "📱 Откройте ios/Runner.xcworkspace в Xcode для архивации"
```

## 🚀 CI/CD с GitHub Actions

### Android CI/CD
```yaml
# .github/workflows/android.yml
name: Build Android

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - uses: subosito/flutter-action@v2
      with:
        flutter-version: '3.16.0'
        
    - name: Install dependencies
      run: flutter pub get
      
    - name: Build APK
      run: flutter build apk --release
      
    - name: Upload APK
      uses: actions/upload-artifact@v3
      with:
        name: release-apk
        path: build/app/outputs/flutter-apk/app-release.apk
```

### iOS CI/CD
```yaml
# .github/workflows/ios.yml
name: Build iOS

on:
  push:
    branches: [ main ]

jobs:
  build:
    runs-on: macos-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - uses: subosito/flutter-action@v2
      with:
        flutter-version: '3.16.0'
        
    - name: Install dependencies
      run: flutter pub get
      
    - name: Build iOS
      run: flutter build ios --release --no-codesign
      
    - name: Upload build
      uses: actions/upload-artifact@v3
      with:
        name: ios-build
        path: build/ios/iphoneos/Runner.app
```

## 📋 Чек-лист перед релизом

### Android
- [ ] Обновлен API URL
- [ ] Протестировано на разных устройствах
- [ ] Проверены разрешения в AndroidManifest.xml
- [ ] Настроена иконка приложения
- [ ] Проверена работа с API
- [ ] Протестированы все функции

### iOS
- [ ] Обновлен API URL
- [ ] Настроен Bundle Identifier
- [ ] Настроено подписание кода
- [ ] Протестировано на симуляторе и устройстве
- [ ] Проверены разрешения в Info.plist
- [ ] Настроена иконка приложения
- [ ] Проверена работа с API

## 🐛 Устранение проблем

### Ошибки сборки Android
```bash
# Очистите кэш Flutter
flutter clean
flutter pub get

# Очистите кэш Gradle
cd android
./gradlew clean
cd ..

# Пересоберите
flutter build apk --release
```

### Ошибки сборки iOS
```bash
# Очистите кэш Flutter
flutter clean
flutter pub get

# Очистите кэш CocoaPods
cd ios
pod deintegrate
pod install
cd ..

# Пересоберите
flutter build ios --release
```

### Проблемы с API
1. Проверьте URL API в `api_service.dart`
2. Убедитесь в доступности Railway приложения
3. Проверьте CORS настройки на сервере
4. Проверьте SSL сертификаты

## 📊 Мониторинг мобильного приложения

### Crashlytics (Firebase)
```yaml
# Добавьте в pubspec.yaml
dependencies:
  firebase_crashlytics: ^3.4.9
```

### Аналитика (Firebase Analytics)
```yaml
# Добавьте в pubspec.yaml
dependencies:
  firebase_analytics: ^10.7.4
```

## 🎉 Готово!

Ваше мобильное приложение готово к релизу!

### Следующие шаги:
1. ✅ Протестируйте на реальных устройствах
2. ✅ Загрузите в Google Play Store / App Store
3. ✅ Настройте мониторинг и аналитику
4. ✅ Подготовьте маркетинговые материалы
5. ✅ Запустите бета-тестирование
