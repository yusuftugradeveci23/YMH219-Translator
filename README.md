# YMH219-Translator — Çok Dilli Çeviri Masaüstü Uygulaması

## Öğrenci Bilgileri
- **Ad Soyad:** Yusuf Tuğra Deveci
- **Öğrenci No:** [Öğrenci Numaran]
- **Bölüm:** Yazılım Mühendisliği (Fırat Üniversitesi)
- **Ders:** YMH219

## Proje Hakkında
Bu proje, **YMH219** dersi kapsamında **.NET 10.0 (Windows Forms)** ile geliştirilmiş; asenkron API çağrıları, hata yönetimi, çeviri geçmişi ve `.txt` olarak dışa aktarma özellikleri sunan çok dilli bir çeviri masaüstü uygulamasıdır.

## Özellikler
- **Çok Dilli Çeviri:** Kaynak ve hedef dil seçimi (`tr`, `en`, `de`, `fr`, `es`, `it`, `ar`, `ru`) ve tek tıkla dil takası (`⇄`).
- **Asenkron Çalışma (`async/await` & `HttpClient`):** Ağ istekleri sırasında kullanıcı arayüzünün donmadan yanıt vermeye devam etmesi.
- **JSON Ayrıştırma (`System.Text.Json`):** MyMemory Translation API'den dönen yanıtların işlenmesi.
- **Hata ve Çevrimdışı Yönetimi:** Boş metin girişleri, ağ/zaman aşımı hataları ve bağlantı kopukluklarının kullanıcıyı bilgilendirecek şekilde ele alınması.
- **Çeviri Geçmişi ve Kaydetme:** Yapılan çevirilerin saat damgasıyla listelenmesi ve `.txt` dosyası olarak kaydedilebilmesi.

## Ekran Görüntüleri
![Çeviri Arayüzü ve Geçmiş](Screenshots/ceviri-ekrani.png)
![Hata Testi ve Uyarı Yönetimi](Screenshots/hata-testi.png)

## Kurulum ve Çalıştırma
1. Depoyu bilgisayarına klonla veya indir:
   `git clone https://github.com/yusuftugradeveci23/YMH219-Translator.git`
2. `YMH219-Translator.slnx` dosyasını **Visual Studio** ile aç.
3. Gerekirse NuGet/SDK bağımlılıklarının yüklendiğinden emin ol ve **`F5`** (veya `dotnet run`) ile uygulamayı çalıştır.

## Kullanılan Teknolojiler ve Servisler
- **Dil ve Çatı:** C#, .NET 10.0, Windows Forms
- **Ağ ve Veri:** `HttpClient`, `System.Text.Json`
- **Çeviri Servisi:** MyMemory Translation API

## Bilinen Sınırlamalar
- Ücretsiz/anahtarsız MyMemory API kullanımında günlük istek/karakter limitleri ve yoğunluk kaynaklı gecikmeler yaşanabilir.
- Uygulama çeviri yapmak için aktif internet bağlantısına ihtiyaç duyar.
- Uzun veya çok satırlı metinlerde serbest çeviri servislerinin bağlam aktarımı ticari motorlara kıyasla daha sınırlı olabilir.