# YMH219-ChatApp — İstemci-Sunucu Chat Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. TCP soketleri üzerinden çalışan basit bir **istemci-sunucu sohbet** sistemi. Bir **sunucu** (ChatServer) bağlantıları kabul eder ve bağlı istemcileri listeler. **İstemciler** (ChatClient) kullanıcı adıyla bağlanır ve birbirleriyle mesajlaşır.

## Kullanılan Teknolojiler

- C# / .NET Framework 4.8
- Windows Forms
- `System.Net.Sockets` — `TcpListener`, `TcpClient`, `NetworkStream`
- `StreamReader` / `StreamWriter` (UTF-8, satır tabanlı mesajlaşma)
- `async` / `await` ile arayüzü dondurmayan ağ işlemleri
- Harici NuGet paketi kullanılmamıştır.

## Proje Yapısı

| Proje / Sınıf | Görevi |
|---|---|
| `ChatServer/Form1` | Sunucuyu başlatır/durdurur, yeni bağlantıları kabul eder, mesajları tüm istemcilere dağıtır, bağlı istemcileri listeler |
| `ChatServer/ClientConnection` | Sunucuya bağlanan **bir istemciyi** temsil eder (kullanıcı adı, IP:port, bağlanma saati, okuma/yazma akışları) |
| `ChatClient/Form1` | Bağlan, Mesaj Gönder, Bağlantıyı Kes işlemleri ve mesaj listesi |
| `ChatClient/ChatConnection` | İstemcinin sunucuyla bağlantısını yönetir; gelen mesajları `MessageReceived` olayı (event) ile forma bildirir |

**İletişim kuralı:** İstemcinin bağlanınca gönderdiği ilk satır kullanıcı adıdır. Sonraki her satır bir mesajdır. Sunucu mesajın başına saat bilgisini ekleyip (`[HH:mm:ss] kullanıcı: mesaj`) tüm istemcilere gönderir.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın veya ZIP olarak indirin.
2. `YMH219-ChatApp.sln` dosyasını **Visual Studio** ile açın.
3. Önce sunucuyu çalıştırın: üstteki başlangıç projesi kutusundan **ChatServer**'ı seçin, **F5**'e basın ve **Sunucuyu Başlat**'a tıklayın (varsayılan port: 5000).
4. İstemci açmak için Çözüm Gezgini'nde **ChatClient** → sağ tık → **Hata Ayıkla → Yeni Örnek Başlat**. Birden fazla istemci için bu adımı tekrarlayın.
5. İstemcide sunucu adresi (`127.0.0.1`), port (`5000`) ve kullanıcı adı girip **Bağlan**'a basın.

> Aynı yerel ağdaki başka bir bilgisayardan bağlanmak için sunucu bilgisayarın IP adresini yazın. Windows Güvenlik Duvarı izin isterse **İzin ver** seçilmelidir.

## Temel Özellikler

- Aynı bilgisayarda veya yerel ağda çalışan sunucu ve birden fazla istemci
- Kullanıcı adı ile bağlanma
- Gönderilen ve alınan mesajlar **zaman bilgisiyle** gösterilir
- **Bağlan**, **Gönder** (Enter tuşu ile de) ve **Bağlantıyı Kes** butonları
- Sunucuda bağlı istemcilerin listesi: kullanıcı adı, IP:port ve bağlanma saati
- Katılma / ayrılma bildirimleri (`*** kullanıcı sohbete katıldı ***`)
- Bağlantı durumu göstergesi (yeşil: bağlı/çalışıyor, kırmızı: bağlı değil/kapalı)
- **Hata yönetimi:** sunucu kapalıyken bağlanma, sunucunun durdurulması veya bağlantının kopması uygulamayı kapatmaz; kullanıcıya mesaj kutusu veya listede bilgi gösterilir
- Birden fazla istemcinin aynı odada sohbet etmesi (isteğe bağlı geliştirme)

## Ekran Görüntüleri

### İki istemci ile sohbet
![Sohbet](screenshots/sohbet.png)

### Sunucu kapalıyken bağlanma hatası
![Bağlantı hatası](screenshots/hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Tüm istemciler tek bir ortak odadadır; özel mesaj özelliği yoktur.
- Mesaj geçmişi dosyaya kaydedilmez; uygulama kapanınca mesajlar silinir.
- Aynı kullanıcı adıyla iki kişi bağlanabilir, isim kontrolü yapılmaz.
- Mesajlar şifrelenmeden gönderilir; yalnızca ders/yerel ağ kullanımı içindir.

## Öğrenci Bilgileri

- **Ad Soyad:** Ezgi Efsa Güleç
- **Öğrenci No:** 250541023
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
