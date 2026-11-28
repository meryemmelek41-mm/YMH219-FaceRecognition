# YMH219 - FaceRecognition: Yüz Tanıma Uygulaması

<div align="center">

![C#](https://img.shields.io/badge/C%23-.NET%206.0-512BD4?style=for-the-badge&logo=dotnet)
![OpenCV](https://img.shields.io/badge/OpenCvSharp4-4.9.0-5C3EE8?style=for-the-badge&logo=opencv)
![GitHub Pages](https://img.shields.io/badge/Live%20Demo-GitHub%20Pages-222?style=for-the-badge&logo=github)

**📹 Gerçek Zamanlı Kamera | 🖼️ Görüntüden Tespit | 👤 Kişi Etiketleme**

[🌐 Canlı Demo](https://meryemmelek41-mm.github.io/YMH219-FaceRecognition/) | [📁 Repo](https://github.com/meryemmelek41-mm/YMH219-FaceRecognition)

</div>

---

## 👩‍💻 Öğrenci Bilgileri

| Alan | Bilgi |
|------|-------|
| **Ad Soyad** | Meryem Melek Şimşek |
| **Öğrenci No** | 250541017 |
| **Ders** | YMH219 - Nesne Tabanlı Programlama |
| **Ödev No** | 5 |
| **Teslim Tarihi** | 30 Kasım 2026 |

---

## 📌 Proje Açıklaması

Bu uygulama **OpenCvSharp4** kütüphanesi ve **Haar Cascade** sınıflandırıcısı kullanarak gerçek zamanlı yüz tespiti ve etiketleme yapar:

- 📹 **Kamera Modu:** Bilgisayar kamerasından canlı görüntü alarak yüzleri çerçeveler
- 🖼️ **Görüntü Modu:** Dosyadan seçilen fotoğrafta yüz tespiti yapar
- 👤 **Kişi Etiketleme:** Tespit edilen yüzlere önceden tanımlanmış kişi etiketleri atar
- 📊 Güven skoru, koordinat ve zaman damgasıyla tespit geçmişi tutar

---

## 🖼️ Ekran Görüntüleri

### Kamera ile Yüz Tespiti
![Kamera Paneli](FaceRecognition/screenshots/camera_panel.png)

### Görüntüden Yüz Tespiti
![Görüntü Paneli](FaceRecognition/screenshots/image_panel.png)

---

## 🏗️ OOP Sınıf Yapısı

| Sınıf | Tür | Sorumluluk | OOP İlkeleri |
|-------|-----|------------|--------------|
| `FaceDetectionModel` | Model | Tespit edilen yüz verisini tutar (konum, etiket, güven, zaman) | Encapsulation, Properties, ToString() override |
| `FaceDetectionService` | Service | OpenCV ile kamera akışı ve yüz tespiti | Encapsulation, Event, IDisposable, Thread |
| `FaceLabelService` | Service | Kişi etiketlerini ve örnek fotoğrafları yönetir | Encapsulation, Dictionary, Factory |
| `FormMain` | View | WinForms arayüzü ve servis entegrasyonu | Composition, Event Handler, SafeInvoke |

---

## 📦 NuGet Paketleri

| Paket | Versiyon | Açıklama |
|-------|----------|----------|
| `OpenCvSharp4` | 4.9.0.20240103 | OpenCV .NET wrapper (yüz tespiti) |
| `OpenCvSharp4.runtime.win` | 4.9.0.20240103 | Windows native kütüphaneleri |
| `OpenCvSharp4.WpfExtensions` | 4.9.0.20240103 | Bitmap dönüşüm yardımcıları |

---

## 🚀 Çalıştırma Talimatları

### Gereksinimler
- **Windows 10/11**
- **Visual Studio 2022** (veya üstü)
- **.NET 6.0 SDK**
- Kamera (kamera modu için)

### Adımlar
```bash
# 1. Repoyu klonla
git clone https://github.com/meryemmelek41-mm/YMH219-FaceRecognition.git
cd YMH219-FaceRecognition

# 2. Visual Studio'da aç
start FaceRecognition.sln

# 3. NuGet paketleri otomatik yüklenir

# 4. haarcascade_frontalface_default.xml dosyasını
#    FaceRecognition/models/ klasöründen bin/ klasörüne kopyala
#    (Proje ile birlikte gelir)

# 5. F5 ile çalıştır
```

### Web Demo (Tüm platformlar)
Web demosu **Google Chrome / Edge**'de çalışır (kamera için HTTPS veya localhost gerekli):  
👉 **https://meryemmelek41-mm.github.io/YMH219-FaceRecognition/**

---

## ✨ Özellikler

| Özellik | Kamera | Görüntü |
|---------|--------|---------|
| Gerçek zamanlı tespit | ✅ | — |
| Dosyadan tespit | — | ✅ |
| Çerçeve çizimi | ✅ | ✅ |
| Güven skoru | ✅ | ✅ |
| Kişi etiketleme | ✅ | ✅ |
| Tespit geçmişi | ✅ | ✅ |
| Rapor kaydetme | ✅ | ✅ |

---

## 📜 Lisans

Bu proje YMH219 dersi ödev amaçlı hazırlanmıştır.
