# 📦 Demirbaş Takip Sistemi

Küçük ve orta ölçekli işletmeler için geliştirilmiş, personel ve demirbaş envanter yönetimi uygulaması.

## 🖥️ Ekran Görüntüleri

> *(Ekran görüntüleri eklenecek)*

## 🚀 Özellikler

- **Kullanıcı Girişi** — Kullanıcı adı ve parola ile güvenli giriş
- **Personel Yönetimi** — Personel ekleme, güncelleme, silme ve listeleme
- **Demirbaş Yönetimi** — Ürün kodu, ürün adı, marka/model bilgileriyle demirbaş takibi
- **Demirbaş Atama** — Hangi personelin hangi demirbaşı kullandığını kayıt altına alma
- **Arama** — Ürün koduna göre hızlı demirbaş arama
- **Tarih Takibi** — İşe giriş tarihi ve demirbaş alış tarihi kaydı

## 🛠️ Teknolojiler

| Teknoloji | Versiyon |
|-----------|----------|
| C# / .NET Framework | 4.7.2 |
| Windows Forms | - |
| MySQL | - |
| MySQL Connector/NET | 8.4.0 |

## ⚙️ Kurulum

### Gereksinimler

- Windows işletim sistemi
- Visual Studio 2019 veya üzeri
- .NET Framework 4.7.2
- MySQL Server
- MySQL Connector/NET 8.4.0

### Veritabanı Kurulumu

MySQL'de aşağıdaki tabloları oluşturun:

```sql
CREATE DATABASE personel;
USE personel;

CREATE TABLE kullanicilar (
    KullaniciAdi VARCHAR(50) NOT NULL,
    Parola       VARCHAR(50) NOT NULL
);

CREATE TABLE personeller (
    tc_no          VARCHAR(11) PRIMARY KEY,
    ad             VARCHAR(50),
    soyad          VARCHAR(50),
    telefon        VARCHAR(15),
    adres          VARCHAR(200),
    email          VARCHAR(100),
    departman      VARCHAR(50),
    ise_giris_tarihi DATE,
    aciklama       TEXT
);

CREATE TABLE demirbastakip (
    urun_kodu   VARCHAR(50) PRIMARY KEY,
    urun_adi    VARCHAR(100),
    alan_kisi   VARCHAR(100),
    alis_tarihi DATE,
    urun_marka  VARCHAR(50),
    urun_model  VARCHAR(50),
    aciklama    TEXT
);
```

### Bağlantı Ayarları

`Form1.cs` ve `FrmDemirbas.cs` dosyalarındaki bağlantı stringini kendi MySQL sunucunuza göre güncelleyin:

```csharp
string connectionString = "server=SUNUCU_ADI;database=personel;uid=KULLANICI;pwd=PAROLA;";
```

### Çalıştırma

1. Repoyu klonlayın
2. Visual Studio ile `DemirbasTakip.sln` dosyasını açın
3. Veritabanını kurun ve bağlantı stringini güncelleyin
4. `Ctrl+F5` ile çalıştırın

## 📁 Proje Yapısı

```
DemirbasTakip/
├── Data/
│   └── Connection.cs          # Veritabanı bağlantı sınıfı
├── Form1.cs                   # Giriş ekranı
├── FrmDemirbas.cs             # Personel yönetimi
├── FrmDemirbasSistemi.cs      # Demirbaş yönetimi
├── Program.cs                 # Uygulama giriş noktası
└── DemirbasTakip.csproj
```

## ⚠️ Bilinen Limitasyonlar

- Bağlantı bilgileri şu an kaynak kodda tanımlıdır; ilerleyen sürümlerde yapılandırma dosyasına taşınacaktır
- Parola şifreleme henüz uygulanmamıştır

## 📄 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.
