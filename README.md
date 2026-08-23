# 🎅 Ded Moroz Finder (Детектор Деда Мороза)

[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-10.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/en-us/apps/maui)
[![YOLOv8](https://img.shields.io/badge/YOLOv8-Object%20Detection-00FFFF?style=for-the-badge&logo=yolo)](https://github.com/ultralytics/ultralytics)
[![ONNX Runtime](https://img.shields.io/badge/ONNX%20Runtime-Mobile%20Inference-005CED?style=for-the-badge&logo=onnx)](https://onnxruntime.ai/)
[![SkiaSharp](https://img.shields.io/badge/SkiaSharp-Graphics%20Engine-FF6F00?style=for-the-badge)](https://github.com/mono/SkiaSharp)
[![Platform Android](https://img.shields.io/badge/Platform-Android%207.0%2B-3DDC84?style=for-the-badge&logo=android)](https://www.android.com/)

**Ded Moroz Finder** — кроссплатформенное мобильное приложение на **.NET MAUI**, использующее нейросеть **YOLOv8** и движок **ONNX Runtime** для обнаружения Деда Мороза (Santa Claus) на фотографиях и в реальном времени с камеры смартфона.

Инференс нейросети выполняется полностью локально (офлайн) на устройстве с использованием оптимизаций ARM NEON / CPU.

---

## 📸 Скриншоты приложения

<p align="center">
  <img src="docs/screenshots/photo_2026-08-23_17-25-54.jpg" width="45%" alt="Главный экран приложения" />
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="docs/screenshots/photo_2026-08-23_17-26-46.jpg" width="45%" alt="Детекция Деда Мороза" />
</p>

---

## ✨ Основные возможности

- 🔍 **AI-детекция Деда Мороза**: локальный запуск обученной нейросети YOLOv8 в формате ONNX для точного поиска и локализации.
- 🎯 **Праздничные рамки (Bounding Boxes)**: отрисовка стильных скругленных неоново-красных рамок с бейджем `🎅 Дед Мороз {Confidence}%`.
- 📸 **Съемка на камеру и выбор из галереи**: поддержка мгновенной съемки фото через камеру устройства или выбор любых снимков из галереи.
- 🔄 **Автоповорот по EXIF**: корректная ориентация мобильных фото при альбомной и портретной съемке.
- 🎨 **Новогодний дизайн «Midnight Frost»**: праздничная полуночно-синяя тема, морозный стеклянный интерфейс и яркие кнопки.
- 🎬 **Плавные анимации**: каскадное появление интерфейса при запуске, праздничная пульсация при обнаружении и отзывчивый отклик на нажатия кнопок.
- ⚡ **Полная автономность**: для работы не требуется интернет или внешний сервер.

---

## 📦 Скачать готовое приложение (APK)

Готовый релизный файл для установки на Android доступен в репозитории:

👉 **[Скачать DedMorozFinder-v1.0.apk](release/DedMorozFinder-v1.0.apk)** *(75 MB, Android 7.0+)*

### Инструкция по установке:
1. Скачайте `.apk` файл на телефон.
2. Разрешите установку из неизвестных источников в настройках безопасности Android.
3. Откройте файл и установите приложение.

---

## 🛠 Архитектура и стек технологий

| Компонент | Технология | Описание |
|---|---|---|
| **Frontend** | [.NET MAUI (.NET 10)](https://dotnet.microsoft.com/maui) | Кроссплатформенный UI фреймворк |
| **Графика** | [SkiaSharp](https://github.com/mono/SkiaSharp) | Рендеринг рамок и предобработка изображений (Letterbox, нормализация) |
| **ML Модель** | [Ultralytics YOLOv8](https://github.com/ultralytics/ultralytics) | Кастомная обученная модель детекции объектов |
| **ML Runtime** | [Microsoft.ML.OnnxRuntime](https://onnxruntime.ai/) | Высокопроизводительный кроссплатформенный инференс ONNX |
| **Паттерн** | MVVM | Чистая модульная архитектура с разделением View и ViewModel |

---

## 📂 Структура проекта

```text
DED_MOROZ_FINDER/
├── DedMorozFinder.MAUI.Client/       # Исходный код мобильного клиента
│   ├── Models/                      # Модели данных (BoundingBox, DetectionResult)
│   ├── Services/                    # Сервисы (YoloV8Detector, ImagePreprocessor, MediaService)
│   ├── ViewModels/                  # ViewModels (MainViewModel)
│   ├── Views/                       # UI страницы и кастомные холсты (MainPage, BoundingBoxDrawable)
│   ├── Resources/                   # Ресурсы (Новогодняя иконка, Splash screen, стили, шрифты)
│   └── Resources/Raw/best.onnx      # Обученная модель YOLOv8 ONNX
├── DedMorozFinder.Trainer/          # Скрипты и пайплайн обучения модели YOLOv8
│   ├── data/dataset/                # Размеченный датасет (Roboflow / YOLO format)
│   └── data/data.yaml               # Конфигурация классов модели
├── docs/screenshots/                # Скриншоты для документации
├── release/                         # Собранный установочный APK файл
└── README.md                        # Документация проекта
```

---

## 💻 Сборка из исходников

### Требования:
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (или новее)
- Установленная рабочая нагрузка MAUI:
  ```bash
  dotnet workload install maui-android
  ```
- Android SDK (API 24+) и подключенное устройство / эмулятор.

### Команды для сборки:

1. **Клонируйте репозиторий**:
   ```bash
   git clone https://github.com/SolomonJSX/DED_MOROZ_FINDER.git
   cd DED_MOROZ_FINDER/DedMorozFinder.MAUI.Client
   ```

2. **Сборка и запуск на подключенном Android устройстве**:
   ```bash
   dotnet build -t:Run -f net10.0-android -p:AndroidAttachDebugger=false
   ```

3. **Сборка релизного APK пакета**:
   ```bash
   dotnet publish -f net10.0-android -c Release -p:AndroidPackageFormat=apk
   ```
   Собранный `.apk` появится в `bin/Release/net10.0-android/publish/`.

---

## 📄 Лицензия

Проект распространяется под лицензией MIT.
