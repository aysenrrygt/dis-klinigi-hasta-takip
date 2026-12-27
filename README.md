# dis-klinigi-hasta-takip

Diş kliniği hasta takip uygulaması (C#, WinForms, MySQL).
Görsel Programlama dersi final projesi.

![Randevular ekranı: seçili randevunun hizmetleri ve toplam tutarı](docs/ekran-goruntuleri/09-randevu-secili.png)

## Özellikler

- **Hastalar, doktorlar, randevular ve hizmetler** için listeleme, ekleme, güncelleme ve silme
- Hastada cinsiyet ve **hastalık bilgisi / notlar** (alerji, kronik hastalık, kullandığı ilaç)
- Doktorun branşı açılır listeden seçilir (branşlar ayrı bir tabloda)
- Randevu ekranında önce branş, sonra o branşın doktorları seçilir; seçilen hastanın notları randevu verilirken görünür
- Randevu durumu: **Bekliyor / Tamamlandı / İptal**. İptal edilen randevu doktorun o saatini boşaltır
- **Hizmetler / Fiyat Listesi** ekranı: muayene, röntgen, dolgu, kanal tedavisi, çekim gibi hizmetler kategorisi ve fiyatıyla tutulur. Ada göre arama ve kategoriye göre süzme vardır
- **Randevuya hizmet ekleme:** Randevu ekranında seçili randevuya adet belirterek hizmet eklenir veya çıkarılır; randevunun **toplam tutarı** hesaplanır. Randevu listesinde her randevunun toplamı görünür
- Hizmetin fiyatı, randevuya eklendiği anda randevuya **kopyalanır**. Fiyat listesi sonradan değişse de eski randevunun tutarı değişmez
- Kullanılmayan hizmet **pasif** yapılabilir: yeni randevuya eklenemez, ama eski randevularda görünmeye devam eder
- Her ekranda ada göre **arama**
- **Doğrulama:** boş alan, TC ve telefon biçimi, geçmiş tarihli randevu, aynı doktora aynı saatte çift randevu, hizmet adı tekrarı, fiyat biçimi, fiyat ve adet sınırları
- **Silme koruması:** silmeden önce onay sorulur; randevusu olan hasta veya doktor silinemez; randevuda kullanılmış hizmet silinemez
- Ekran açıkken başka bir yerden silinen kayıtlarda anlaşılır uyarı verilir ve liste kendiliğinden yenilenir
- Veritabanı kapalıyken program çökmez, Türkçe uyarı gösterir (bir işlemde tek uyarı)
- Veritabanı şifresi kodda değil, depoya gönderilmeyen `App.config` dosyasındadır

## Kurulum

### Gerekenler
- Windows, .NET 8 SDK (veya .NET masaüstü iş yükü yüklü Visual Studio 2022)
- MySQL Server 8.x (en az 8.0.16; tablolardaki `CHECK` kuralları bu sürümden itibaren uygulanır)

### 1. Veritabanını oluşturun
`veritabani/dis_klinigi.sql` dosyası veritabanını, **6 tabloyu** ve örnek kayıtları oluşturur:
7 branş, 5 hasta, 6 doktor, 6 randevu, 20 hizmet ve randevulara bağlı 9 hizmet satırı.

- **MySQL Workbench ile:** File → Open SQL Script → `veritabani/dis_klinigi.sql` → şimşek simgesi (Execute).
- **Komut satırından:**
  ```
  mysql -u root -p < veritabani/dis_klinigi.sql
  ```

> Dosya tabloları silip baştan oluşturur. Tekrar çalıştırırsanız eklediğiniz kayıtlar silinir ve örnek kayıtlara dönülür.

> **Türkçe karakterler hakkında:** Dosyanın ilk satırı `SET NAMES utf8mb4;` komutudur. Dosya UTF-8 olarak kaydedilmiştir; bu satır MySQL'e "gelen metinler UTF-8" der. Böylece dosya Windows komut satırından `mysql -u root -p < ...` ile çalıştırıldığında da "Ayşe", "Görüntüleme", "İptal" gibi değerler bozulmadan kaydedilir. Bu satırı silmeyin.

### 2. Bağlantı ayarını yapın (App.config)
Veritabanı şifresi kodun içinde değil, `App.config` dosyasında tutulur. Bu dosya `.gitignore` içinde olduğu için GitHub'a gönderilmez. Depoda sadece şifresiz örneği vardır.

1. `görsel programlama diş kliniği/App.config.ornek` dosyasını aynı klasöre **`App.config`** adıyla kopyalayın.
2. İçindeki satırda kendi bilgilerinizi yazın:
   ```xml
   <add name="DisKlinigi"
        connectionString="Server=127.0.0.1;Port=3306;Database=dis_klinigi;Uid=root;Pwd=SIFRENIZI_YAZIN;" />
   ```
   - `Uid`: MySQL kullanıcı adınız (genelde `root`)
   - `Pwd`: MySQL şifreniz
   - MySQL farklı bir portta çalışıyorsa `Port` değerini de değiştirin.

### 3. Projeyi çalıştırın
`görsel programlama diş kliniği/görsel programlama diş kliniği.sln` dosyasını Visual Studio ile açıp **F5**'e basın.
Komut satırından çalıştırmak için:
```
dotnet run --project "görsel programlama diş kliniği"
```
NuGet paketleri (MySql.Data, System.Configuration.ConfigurationManager, FontAwesome.Sharp) ilk derlemede otomatik indirilir.

**Sık görülen hatalar**
| Mesajdaki ayrıntı | Sebep |
|---|---|
| Bağlantı bilgisi bulunamadı | `App.config` oluşturulmamış (2. adım) |
| Unable to connect to any of the specified MySQL hosts | MySQL sunucusu çalışmıyor ya da port yanlış |
| Access denied for user | Kullanıcı adı veya şifre yanlış |
| Unknown database 'dis_klinigi' | SQL dosyası çalıştırılmamış (1. adım) |
| Table 'dis_klinigi.hizmetler' doesn't exist | Veritabanı eski bir SQL dosyasıyla kurulmuş; güncel `dis_klinigi.sql` dosyasını tekrar çalıştırın (1. adım) |

## Mimari (N-Layer)

Proje, derste istenen katmanlı yapıyı izler:

```
Formlar  ──►  Validator  ──►  Service  ──►  Repository  ──►  Model
                                              │
                                            MySQL   (SQL sadece Repository'de)
```

Veri formdan çıktıktan sonra önce Validator kontrolünden geçer, uygunsa Repository'ye gider. Kodda bu sırayı **Service** yönetir: Form sadece Service'i çağırır, Service önce Validator'ı, sonra Repository'yi çağırır. Böylece form, kontrolü atlayıp veritabanına yazamaz.

| Katman | Klasör | Görevi |
|---|---|---|
| **Form** | `Forms/` | Ekranlar. Kullanıcıdan bilgiyi alır, bir Model nesnesine koyar ve **sadece Service'i** çağırır. SQL veya Repository bilmez. |
| **Validator** | `Validators/` | "Bu veri kaydedilebilir mi?" sorusunu cevaplar. Hata varsa Türkçe mesaj döner. Veritabanına sorması gereken kontrolleri (TC tekrarı, çift randevu, hizmet adı tekrarı, hizmet randevuda kullanılmış mı, seçilen kayıt hâlâ duruyor mu) Repository'nin hazır metotlarıyla yapar. |
| **Service** | `Services/` | İşin sırasını yönetir: **önce Validator'a kontrol ettirir, sorun yoksa Repository'yi çağırır.** Formun tanıdığı tek katmandır. İş kuralları da buradadır (yeni randevu "Bekliyor" başlar; randevuya eklenen hizmetin fiyatı o anki fiyat listesinden kopyalanır). |
| **Repository** | `Repositories/` | Veritabanı işlemleri. Projedeki **tüm SQL sorguları burada** ve hepsi parametrelidir. Bağlantılar `using` ile açılıp kapanır. |
| **Model** | `Models/` | Tablolardaki bir satırın C# karşılığı (`Brans`, `Hasta`, `Doktor`, `Randevu`, `Hizmet`, `RandevuHizmeti`). Sadece veri taşır. |

Örnek akış (yeni hasta kaydı):
1. `HastaForm.btnKaydet_Click`: Kutulardan bir `Hasta` oluşturur ve `hastaService.Ekle(hasta)` metodunu çağırır.
2. `HastaService.Ekle`: Önce `hastaValidator.Dogrula(hasta)` metodunu çağırır.
3. `HastaValidator.Dogrula`: Boş alan ve TC/telefon biçimini kontrol eder, `hastaRepository.TcVarMi` ile TC tekrarına bakar. Hata varsa mesaj döner ve kayıt yapılmaz.
4. Hata yoksa `HastaRepository.Ekle`: Parametreli `INSERT` sorgusunu çalıştırır.
5. Form sonucu MessageBox ile gösterir ve listeyi yeniler.

Örnek akış (randevuya hizmet ekleme):
1. Randevu ekranında listeden bir randevu seçilir; alttaki "Randevunun Hizmetleri" bölümünde hizmet ve adet seçilip **Ekle**'ye basılır. `RandevuForm.btnHizmetEkle_Click` bir `RandevuHizmeti` (`RandevuId`, `HizmetId`, `Adet`) oluşturur ve `randevuHizmetService.Ekle(satir)` metodunu çağırır.
2. `RandevuHizmetService.Ekle`: Önce `RandevuHizmetValidator.Dogrula(satir)` çağrılır: randevu ve hizmet seçilmiş ve hâlâ kayıtlı mı, hizmet aktif mi, adet 1-99 arasında mı, bu hizmet bu randevuda zaten var mı?
3. Hata yoksa Service hizmetin **o anki fiyatını** `BirimFiyat` alanına kopyalar ve `RandevuHizmetRepository.Ekle` parametreli `INSERT` sorgusunu çalıştırır.
4. Form randevunun hizmet tablosunu ve toplam tutarını yeniler (`HizmetleriYenile`); randevu listesindeki "Toplam (TL)" sütunu da güncellenir, seçili randevu seçili kalır.

Örnek akış (hizmet kaydı ve fiyat kutusu):
1. `HizmetForm.btnKaydet_Click`: Ad, kategori ve aktiflikten bir `Hizmet` oluşturur; Fiyat kutusundaki metni (`txtFiyat.Text`) **olduğu gibi** `hizmetService.Ekle(hizmet, txtFiyat.Text)` ile Service'e verir.
2. `HizmetService.Ekle`: `hizmetValidator.Dogrula(hizmet, fiyatMetni)` metodunu çağırır.
3. `HizmetValidator.Dogrula`: Metnin biçimine bakar (`FiyatMetniniCevir`), uygunsa sayıya çevirip `hizmet.Fiyat` alanına yazar, sonra 0'dan büyük mü ve üst sınırı aşıyor mu diye bakar. Hata varsa mesaj döner ve imleç Fiyat kutusuna gider.
4. Hata yoksa `HizmetRepository.Ekle` parametreli `INSERT` sorgusunu çalıştırır.

Diğer dosyalar:
- `Baglanti.cs`: Bağlantı bilgisini `App.config` dosyasından okuyup `MySqlConnection` verir.
- `Forms/Tema.cs`: Bütün renkler tek yerde tanımlıdır.
- `Repositories/AramaDeseni.cs`: Arama metnini SQL'deki `LIKE` için hazırlar; `%`, `_` ve `\` karakterlerinin önüne `\` koyar, böylece bunlar joker değil düz harf olarak aranır.

## Veritabanı Tabloları

```
branslar (1) ──< doktorlar (1) ──< randevular >── (1) hastalar
randevular (1) ──< randevu_hizmetleri >── (1) hizmetler
```
`(1) ──<` "bire çok" demektir: bir branşta çok doktor, bir doktorun çok randevusu, bir randevuda çok hizmet satırı olabilir.

**branslar** (ayrı ekranı yoktur; kayıtlar SQL dosyasından gelir)
| Sütun | Tip | Açıklama |
|---|---|---|
| id | INT, PK, AUTO_INCREMENT | |
| ad | VARCHAR(100), UNIQUE | Örn. Ortodonti. Aynı branş iki kez eklenemez |

**hastalar**
| Sütun | Tip | Açıklama |
|---|---|---|
| id | INT, PK, AUTO_INCREMENT | |
| tc_kimlik_no | CHAR(11), UNIQUE | Aynı TC iki kez kaydedilemez |
| ad | VARCHAR(50) | |
| soyad | VARCHAR(50) | |
| telefon | VARCHAR(11) | 05XXXXXXXXX |
| dogum_tarihi | DATE | |
| cinsiyet | ENUM('Kadın', 'Erkek', 'Belirtilmemiş') | Seçilmesi zorunlu |
| notlar | TEXT | Alerji, kronik hastalık, kullandığı ilaç. Boş olabilir |

**doktorlar**
| Sütun | Tip | Açıklama |
|---|---|---|
| id | INT, PK, AUTO_INCREMENT | |
| ad | VARCHAR(50) | |
| soyad | VARCHAR(50) | |
| brans_id | INT, FK → branslar.id | `ON DELETE RESTRICT`: branşında doktor olan branş silinemez |
| telefon | VARCHAR(11) | 05XXXXXXXXX |

**randevular**
| Sütun | Tip | Açıklama |
|---|---|---|
| id | INT, PK, AUTO_INCREMENT | |
| hasta_id | INT, FK → hastalar.id | `ON DELETE RESTRICT`: randevusu olan hasta silinemez |
| doktor_id | INT, FK → doktorlar.id | `ON DELETE RESTRICT`: randevusu olan doktor silinemez |
| randevu_tarihi | DATETIME | |
| aciklama | VARCHAR(255) | |
| durum | ENUM('Bekliyor', 'Tamamlandı', 'İptal') | Yeni randevu `Bekliyor` başlar |
| dolu_saat | DATETIME, MySQL'in hesapladığı sütun | İptal edilen randevuda `NULL`, diğerlerinde `randevu_tarihi` |

`(doktor_id, dolu_saat)` için UNIQUE kural vardır: aynı doktora aynı saatte ikinci **aktif** randevu veritabanı seviyesinde de engellenir. İptal edilen randevunun `dolu_saat` değeri `NULL` olduğu ve UNIQUE kuralı `NULL` değerleri birbirinin aynısı saymadığı için, iptal edilen saate yeni randevu verilebilir.

Randevunun toplam tutarı tabloda ayrı bir sütun olarak **tutulmaz**; listelenirken `randevu_hizmetleri` tablosundan alt sorguyla hesaplanır (`SUM(adet * birim_fiyat)`, hizmeti olmayan randevuda `0`).

**hizmetler** (fiyat listesi)
| Sütun | Tip | Açıklama |
|---|---|---|
| id | INT, PK, AUTO_INCREMENT | |
| ad | VARCHAR(100), UNIQUE | Örn. Panoramik röntgen. Aynı adla iki hizmet olamaz |
| kategori | ENUM('Muayene', 'Görüntüleme', 'Dolgu ve Kanal', 'Cerrahi', 'Protez', 'Ortodonti', 'Diğer') | Seçilmesi zorunlu |
| fiyat | DECIMAL(10,2), `CHECK (fiyat > 0)` | TL, KDV dahil. 0 veya eksi fiyat veritabanı tarafından da reddedilir |
| aktif | TINYINT(1), varsayılan 1 | 1 = randevuya eklenebilir, 0 = pasif (listede durur, yeni randevuya eklenemez) |

**randevu_hizmetleri** (bir randevuda yapılan hizmetler)
| Sütun | Tip | Açıklama |
|---|---|---|
| id | INT, PK, AUTO_INCREMENT | |
| randevu_id | INT, FK → randevular.id | `ON DELETE CASCADE`: randevu silinince ona bağlı hizmet satırları da silinir |
| hizmet_id | INT, FK → hizmetler.id | `ON DELETE RESTRICT`: randevuda kullanılmış hizmet silinemez |
| adet | INT, varsayılan 1, `CHECK (adet > 0)` | Uygulamada 1 ile 99 arası girilebilir |
| birim_fiyat | DECIMAL(10,2) | Hizmetin, randevuya **eklendiği andaki** fiyatının kopyası |

`(randevu_id, hizmet_id)` için UNIQUE kural vardır: aynı hizmet aynı randevuya iki ayrı satır olarak eklenemez; birden fazla yapıldıysa `adet` kullanılır.

**Fiyat neden kopyalanıyor?** Fiyat listesi her yıl değişir. Satırda sadece `hizmet_id` tutulup fiyat her seferinde `hizmetler` tablosundan okunsaydı, fiyat güncellendiğinde geçmiş randevuların tutarı da değişirdi. `birim_fiyat` o günkü fiyatı sakladığı için eski randevuların tutarı hep aynı kalır.

## Hizmetler ve Fiyat Listesi

Örnek fiyatların kaynağı: **Türk Dişhekimleri Birliği (TDB) 2026 Yılı Rehber Tarife Kitapçığı**. Fiyatlar **KDV dahildir (%10)** ve Türk lirasıdır. "TDB no" sütunu, hizmetin tarifedeki kalem numarasıdır.

> **Not:** Bu fiyatlar yalnızca **örnek veridir**. Uygulamanın denenebilmesi için rehber tarifeden alınmıştır; herhangi bir kliniğin gerçek fiyatı değildir. Gerçek kullanımda fiyatlar Hizmetler ekranından değiştirilebilir.

| # | Hizmet | Kategori | Fiyat (TL, KDV dahil) | TDB no |
|---|---|---|---:|---|
| 1 | Diş hekimi muayenesi | Muayene | 1.650,00 | 1-1 |
| 2 | Uzman diş hekimi muayenesi | Muayene | 2.035,00 | 1-2 |
| 3 | Panoramik röntgen | Görüntüleme | 2.040,00 | 1-18 |
| 4 | Periapikal röntgen | Görüntüleme | 830,00 | 1-14 |
| 5 | Diş çekimi | Cerrahi | 2.475,00 | 5-1 |
| 6 | Komplikasyonlu diş çekimi | Cerrahi | 4.950,00 | 5-2 |
| 7 | Gömülü diş operasyonu | Cerrahi | 7.975,00 | 5-3 |
| 8 | Kompozit dolgu (bir yüzlü) | Dolgu ve Kanal | 3.375,00 | 2-4 |
| 9 | Kompozit dolgu (iki yüzlü) | Dolgu ve Kanal | 4.235,00 | 2-5 |
| 10 | Kompozit dolgu (üç yüzlü) | Dolgu ve Kanal | 5.300,00 | 2-6 |
| 11 | Kanal tedavisi (tek kanal) | Dolgu ve Kanal | 4.610,00 | 2-27 |
| 12 | Kanal tedavisi (iki kanal) | Dolgu ve Kanal | 7.220,00 | 2-28 |
| 13 | Kanal tedavisi (üç kanal) | Dolgu ve Kanal | 10.350,00 | 2-29 |
| 14 | Zirkonyum kron | Protez | 13.750,00 | 4-51 |
| 15 | İmplant cerrahisi (implant hariç) | Cerrahi | 22.440,00 | 5-34 |
| 16 | Gece plağı (yumuşak) | Protez | 5.885,00 | 4-17 |
| 17 | Ortodontik tedavi (Angle Sınıf I) | Ortodonti | 40.910,00 | 7-10 |
| 18 | Diş taşı temizliği (tek çene) | Diğer | 3.300,00 | 6-1 |
| 19 | Fissür örtücü (tek diş) | Diğer | 1.445,00 | 3-2 |
| 20 | Diş beyazlatma (tek çene, malzeme hariç) | Diğer | 11.935,00 | 2-47 |

**Örnek randevulara bağlı hizmetler** (9 satır)
| Randevu | Hasta – Doktor | Hizmetler | Toplam (TL) |
|---|---|---|---:|
| 1 | Ayşe Yılmaz – Selin Arslan, 12.07.2027 09:00 | Uzman diş hekimi muayenesi | 2.035,00 |
| 2 | Mehmet Kaya – Burak Öztürk, 12.07.2027 10:30 | Gömülü diş operasyonu + Panoramik röntgen | 10.015,00 |
| 3 | Zeynep Demir – Gizem Yurt, 13.07.2027 14:00 | Diş hekimi muayenesi + 2 × Periapikal röntgen | 3.310,00 |
| 4 | Elif Şahin – Deniz Koç, 03.08.2027 11:00 | 2 × Kompozit dolgu (bir yüzlü) + 2 × Fissür örtücü | 9.640,00 |
| 5 | Ali Çelik – Can Erdem, 15.09.2027 15:30 | Periapikal röntgen + Kanal tedavisi (tek kanal) | 5.440,00 |
| 6 | Zeynep Demir – Selin Arslan, 12.07.2027 09:00 (İptal) | — | 0,00 |

**Hizmetler / Fiyat Listesi ekranı:** Solda "Hizmet Bilgileri": Hizmet Adı, Kategori (listeden seçilir), Fiyat (TL, KDV dahil) ve "Aktif (randevuya eklenebilir)" kutusu ile Kaydet / Güncelle / Sil / Temizle düğmeleri; sağda "Ada göre ara:" kutusu, "Kategori:" süzgeci ("Hepsi" ya da 7 kategoriden biri) ve hizmet listesi (Hizmet, Kategori, Fiyat (TL), Aktif). Fiyat kutusu sade bir metin kutusudur; fiyat binlik ayracı olmadan yazılır (örnek: `1500` ya da `1500,50`; kural aşağıda "Doğrulama ve İş Kuralları"nda). Listeden bir hizmet seçilince fiyatı kutuya binlik ayracı olmadan yazılır (Türkçe Windows'ta `1500,50`), listedeki Fiyat (TL) sütununda ise `1.500,50` biçiminde görünür.

![Hizmetler / Fiyat Listesi ekranı](docs/ekran-goruntuleri/11-hizmetler.png)

**Randevu ekranındaki hizmet bölümü:** Randevu listesinin altında "Randevunun Hizmetleri" bölümü vardır. Listeden bir randevu seçilince o randevunun hizmetleri küçük bir tabloda görünür (Hizmet, Adet, Birim Fiyat (TL), Tutar (TL)) ve sağ altta **Toplam Tutar** yazar (örn. "Toplam Tutar: 3.310,00 TL"). "Hizmet:" açılır listesinde yalnızca **aktif** hizmetler "Diş çekimi (2.475,00 TL)" biçiminde görünür; "Adet:" kutusunda 1 ile 99 arasında seçilir. **Ekle** düğmesi hizmeti randevuya ekler (hizmet listesi ya da adet kutusundayken Enter da Ekle'yi çalıştırır), **Çıkar** düğmesi küçük tabloda seçili satırı onay alarak randevudan çıkarır. Randevu seçili değilken hizmet listesi, adet kutusu ve Ekle kapalıdır; Çıkar ayrıca tablodan bir satır seçilmesini bekler. Randevu listesinde de her randevu için "Toplam (TL)" sütunu vardır.

## Doğrulama ve İş Kuralları

| Alan | Kural |
|---|---|
| TC Kimlik No | Boş olamaz; 11 hane, yalnızca 0-9 rakamları, 0 ile başlamaz; başka hastada kayıtlı olamaz |
| Ad, Soyad | Boş olamaz; en fazla 50 karakter |
| Telefon | Boş olamaz; `05` ile başlayan 11 haneli numara, yalnızca 0-9 rakamları |
| Doğum tarihi | Bugünden sonra veya 1900'den önce olamaz |
| Cinsiyet | Seçilmek zorunda; sadece Kadın, Erkek veya Belirtilmemiş |
| Hastalık bilgisi / notlar | Boş bırakılabilir; en fazla 1000 karakter |
| Branş (doktor) | Listeden seçilmek zorunda |
| Randevu | Hasta ve doktor seçilmeli; geçmiş tarihe verilemez; aynı doktorun aynı saatte iptal edilmemiş başka randevusu olamaz; açıklama en fazla 255 karakter |
| Randevu durumu | Bekliyor, Tamamlandı veya İptal. Yeni randevu her zaman Bekliyor başlar; durum güncellemeyle değişir. İptal edilmiş bir randevu, saati bu arada dolduysa tekrar Bekliyor yapılamaz |
| Randevu güncelleme | Geçmiş tarih kontrolü sadece tarih değiştirildiyse yapılır (tarihi geçmiş eski bir randevunun açıklaması düzeltilebilir) |
| Hizmet adı | Boş olamaz; en fazla 100 karakter; başka bir hizmette kullanılamaz |
| Hizmet kategorisi | Seçilmek zorunda; sadece listedeki 7 kategoriden biri |
| Hizmet fiyatı | Boş olamaz ("Fiyat boş bırakılamaz."); yalnızca rakam, isteğe bağlı **tek** ondalık ayracı (nokta ya da virgül) ve ayraçtan sonra 1-2 rakam; binlik ayracı ve başka her şey reddedilir; 0'dan büyük olmalı; en fazla 99.999.999,99 TL |
| Randevuya hizmet ekleme | Önce listeden bir randevu seçilmeli; hizmet seçilmeli ve **aktif** olmalı; adet 1 ile 99 arasında olmalı; aynı hizmet aynı randevuya ikinci kez eklenemez (adedi değiştirmek için hizmet çıkarılıp yeniden eklenir) |
| Randevudan hizmet çıkarma | Tablodan bir hizmet satırı seçilmeli; satır ekranda seçili randevuya ait olmalı |

Hatalar Türkçe olarak tek mesajda listelenir ve imleç ilk hatalı alana gider.

**Fiyat nasıl yazılır?** Hizmetler ekranındaki Fiyat kutusu sade bir metin kutusudur. Kural `HizmetValidator` içinde (`FiyatMetniniCevir`) uygulanır ve bilgisayarın bölge ayarından **bağımsızdır**: Türkçe ya da İngilizce Windows'ta aynı sonuç çıkar.
- Kabul edilir: `1500`, `1500,5`, `1500,50`, `1500.50`, `0,5` (nokta da virgül de ondalık ayracı sayılır).
- Reddedilir: `1.500`, `1,500`, `1.500,50`, `1,500.50` (binlik ayracı), `1500.`, `,50`, `1500,555`, boşluk, harf, eksi ya da artı işareti. Program ne kastedildiğini tahmin etmez; şu uyarıyı verir ve imleci Fiyat kutusuna götürür: "Fiyatı binlik ayracı kullanmadan yazın. Örnek: 1500 ya da 1500,50"
- Biçim doğruysa sayı ayrıca kontrol edilir: 0 için "Fiyat 0'dan büyük olmalıdır.", üst sınırı aşan değer için "Fiyat en fazla 99.999.999,99 TL olabilir."

**Hata durumlarında program ne yapar?**
- TC ve telefon kutularına yalnızca 0-9 rakamları yazılabilir. Yapıştırılan Arapça (١٢٣) ya da tam genişlikli (１２３) rakamlar Kaydet'te reddedilir.
- Ekranda seçiliyken başka bir yerden (ör. başka bir bilgisayardan) silinmiş bir kayıtta Güncelle ya da Sil'e basılırsa "Kayıt bulunamadı, listeyi yenileyin." uyarısı çıkar; ardından kutular temizlenir ve liste **kendiliğinden yenilenir**.
- Listede görünen ama bu arada silinmiş bir hasta, doktor (Randevular ekranı) ya da branş (Doktorlar ekranı) seçilip kaydedilirse veritabanı hatası yerine anlamlı bir uyarı çıkar (örn. "Seçilen doktor bulunamadı, silinmiş olabilir. Randevular ekranını yeniden açıp doktoru tekrar seçin.") ve imleç ilgili kutuya gider.
- Randevuya hizmet eklerken randevu ya da hizmet bu arada silinmişse uyarı çıkar; randevu silinmişse randevu listesi, hizmet silinmişse hizmet listesi kendiliğinden yenilenir.
- Hizmet çıkarılırken satırın ekranda seçili randevuya ait olduğu Service/Validator katmanında (`RandevuHizmetValidator.SilmeDogrula`) ayrıca doğrulanır; değilse hiçbir şey silinmez ("Bu hizmet satırı seçili randevuya ait değil, çıkarılmadı.").
- Arama kutularında `%` ve `_` joker değil, düz harf olarak aranır.
- Veritabanına ulaşılamazsa bir işlemde yalnızca **bir** "Veritabanı Hatası" kutusu çıkar; arama kutusunda her harfte yeniden denenmez, kutuya yeniden girilince denenir.
- Randevu ekranındaki Açıklama kutusunda Enter yeni satıra geçer, randevuyu kaydetmez.

**Silme kuralları**
- Her silmeden önce onay sorulur.
- Randevusu olan **hasta** veya **doktor** silinemez; önce randevuları silinmelidir.
- Doktoru olan **branş** silinemez (branş ekranı yoktur; bu kural veritabanındaki `ON DELETE RESTRICT` ile korunur).
- Bir randevuda kullanılmış **hizmet** silinemez. Program uyarı verir ve hizmetin **pasif** yapılmasını önerir (hizmet seçilip "Aktif" işareti kaldırılır, Güncelle'ye basılır). Pasif hizmet yeni randevuya eklenemez, ama eklendiği eski randevularda görünmeye ve tutara sayılmaya devam eder.

![Randevuda kullanılmış hizmet silinemez uyarısı](docs/ekran-goruntuleri/12-hizmet-silinemez.png)

- Bir **randevu** silinince ona bağlı hizmet satırları da silinir (`ON DELETE CASCADE`); silme onayı bunu ayrıca belirtir: "Bu randevuya eklenmiş hizmet satırları da silinecektir."
- Randevudaki bir hizmet satırı **Çıkar** ile silinebilir; önce "… hizmetini bu randevudan çıkarmak istediğinize emin misiniz?" diye onay sorulur (varsayılan cevap "Hayır"). Bu, hizmetin kendisini fiyat listesinden silmez.

## Ekran Görüntüleri

**Ana ekran ve Hastalar:** Solda menü (Hastalar, Doktorlar, Randevular, Hizmetler; en altta Çıkış), üstte açık ekranın başlığı ("Hasta İşlemleri", "Doktor İşlemleri", "Randevu İşlemleri", "Hizmetler / Fiyat Listesi"), ortada seçilen ekran. Program Hastalar ekranıyla açılır: solda giriş alanları ve düğmeler, sağda ada göre arama ve hasta listesi.

![Hastalar ekranı](docs/ekran-goruntuleri/01-hastalar.png)

**Hasta seçili:** Listeden bir hasta seçilince bilgileri ve hastalık bilgisi / notları kutulara dolar, Güncelle ve Sil etkinleşir.

![Hastalar ekranında seçili hasta](docs/ekran-goruntuleri/02-hasta-secili.png)

**Doğrulama uyarısı:** Eksik ya da hatalı alanlarla Kaydet'e basılınca bütün hatalar Türkçe olarak tek mesajda listelenir.

![Doğrulama uyarısı](docs/ekran-goruntuleri/03-dogrulama-hatasi.png)

**Doktorlar:** Branş açılır listeden seçilir; listede Branş sütunu vardır.

![Doktorlar ekranı](docs/ekran-goruntuleri/04-doktorlar.png)

**Randevular:** Önce branş, sonra o branşın doktoru seçilir; seçilen hastanın notları salt okunur kutuda görünür. Listede Durum ve "Toplam (TL)" sütunları vardır. Randevu seçili değilken alttaki hizmet bölümü kapalıdır.

![Randevular ekranı](docs/ekran-goruntuleri/08-randevular.png)

**Randevu seçili ve hizmet bölümü:** Seçili randevunun hizmetleri, adetleri, birim fiyatları, tutarları ve toplam tutar (örnekte Mehmet Kaya'nın randevusu: Gömülü diş operasyonu + Panoramik röntgen = 10.015,00 TL).

![Randevular ekranında seçili randevu ve hizmetleri](docs/ekran-goruntuleri/09-randevu-secili.png)

**Çift randevu uyarısı:** Aynı doktora aynı saatte ikinci (iptal edilmemiş) randevu verilemez.

![Çift randevu uyarısı](docs/ekran-goruntuleri/10-cift-randevu.png)

**Hizmetler / Fiyat Listesi:** 20 örnek hizmet kategorisi, fiyatı ve aktifliğiyle listelenir; ada göre arama ve kategori süzgeci vardır. Randevuda kullanılmış bir hizmet silinmek istenince program silmez, pasif yapmayı önerir (görüntüler yukarıda, "Hizmetler ve Fiyat Listesi" ve "Silme kuralları" bölümlerinde).

![Hizmetler / Fiyat Listesi ekranı](docs/ekran-goruntuleri/11-hizmetler.png)

**Veritabanına ulaşılamayınca:** Program çökmez, "Veritabanı Hatası" başlıklı Türkçe bir uyarı gösterir (bir işlemde tek uyarı).

![Veritabanı Hatası uyarısı](docs/ekran-goruntuleri/05-veritabani-kapali.png)

**Pencere boyutu:** Ekranlar pencere büyütülünce genişler; pencere en küçük boyutta (1100×700) da bütün düğmelere ulaşılır; bu boyutta bazı uzun tablo sütunlarının yazısı kesik görünebilir.

![Büyütülmüş pencerede Randevular ekranı](docs/ekran-goruntuleri/06-buyutulmus.png)

![En küçük pencere boyutunda Randevular ekranı](docs/ekran-goruntuleri/07-minimum-boyut.png)
