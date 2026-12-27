SET NAMES utf8mb4;
-- =====================================================================
-- Diş Kliniği Hasta Takip - veritabanı kurulum dosyası
-- Bu dosya çalıştırıldığında veritabanı, 6 tablo ve örnek kayıtlar oluşur.
-- DİKKAT: Tablolar varsa silinip baştan oluşturulur (içindeki veriler gider).
--
-- İlk satırdaki SET NAMES utf8mb4: Dosya UTF-8 kaydedilmiştir. Bu satır MySQL'e
-- "gelen metinler UTF-8" der; böylece dosya Windows komut satırından
-- (mysql -u root -p < dis_klinigi.sql) çalıştırılsa bile ş, ğ, İ gibi harfler bozulmaz.
-- =====================================================================

CREATE DATABASE IF NOT EXISTS dis_klinigi
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_turkish_ci;

USE dis_klinigi;

-- Silme sırası önemlidir: başka tabloya bağlı (foreign key) olan tablo önce silinir.
DROP TABLE IF EXISTS randevu_hizmetleri;
DROP TABLE IF EXISTS randevular;
DROP TABLE IF EXISTS hastalar;
DROP TABLE IF EXISTS doktorlar;
DROP TABLE IF EXISTS branslar;
DROP TABLE IF EXISTS hizmetler;

-- ---------------------------------------------------------------------
-- 1) branslar  (ayrı bir ekranı yok; branşlar bu dosyadan gelir)
-- ---------------------------------------------------------------------
CREATE TABLE branslar (
    id  INT          NOT NULL AUTO_INCREMENT,
    ad  VARCHAR(100) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uk_branslar_ad (ad)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 2) hastalar
-- cinsiyet: sadece üç değerden biri olabilir (ENUM).
-- notlar: alerji, kronik hastalık, kullanılan ilaç gibi bilgiler; boş olabilir.
-- ---------------------------------------------------------------------
CREATE TABLE hastalar (
    id            INT          NOT NULL AUTO_INCREMENT,
    tc_kimlik_no  CHAR(11)     NOT NULL,
    ad            VARCHAR(50)  NOT NULL,
    soyad         VARCHAR(50)  NOT NULL,
    telefon       VARCHAR(11)  NOT NULL,
    dogum_tarihi  DATE         NOT NULL,
    cinsiyet      ENUM('Kadın', 'Erkek', 'Belirtilmemiş') NOT NULL,
    notlar        TEXT         NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uk_hastalar_tc (tc_kimlik_no)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 3) doktorlar  (brans_id -> branslar.id)
-- ON DELETE RESTRICT: branşında doktor olan branş silinemez.
-- ---------------------------------------------------------------------
CREATE TABLE doktorlar (
    id        INT          NOT NULL AUTO_INCREMENT,
    ad        VARCHAR(50)  NOT NULL,
    soyad     VARCHAR(50)  NOT NULL,
    brans_id  INT          NOT NULL,
    telefon   VARCHAR(11)  NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT fk_doktorlar_brans FOREIGN KEY (brans_id)
        REFERENCES branslar (id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 4) randevular  (hasta_id -> hastalar.id, doktor_id -> doktorlar.id)
-- ON DELETE RESTRICT: randevusu olan hasta veya doktor silinemez.
-- durum: yeni randevu 'Bekliyor' başlar; sonra 'Tamamlandı' veya 'İptal' yapılabilir.
-- dolu_saat: MySQL'in kendi hesapladığı sütun. İptal edilmiş randevuda NULL,
--   diğerlerinde randevu_tarihi olur. UNIQUE kuralı bu sütuna konduğu için
--   aynı doktora aynı saatte iki "aktif" randevu verilemez; ama iptal edilen
--   randevunun saati boşalır (UNIQUE, NULL değerleri birbirinin aynısı saymaz).
-- ---------------------------------------------------------------------
CREATE TABLE randevular (
    id              INT          NOT NULL AUTO_INCREMENT,
    hasta_id        INT          NOT NULL,
    doktor_id       INT          NOT NULL,
    randevu_tarihi  DATETIME     NOT NULL,
    aciklama        VARCHAR(255) NOT NULL DEFAULT '',
    durum           ENUM('Bekliyor', 'Tamamlandı', 'İptal') NOT NULL DEFAULT 'Bekliyor',
    dolu_saat       DATETIME GENERATED ALWAYS AS
                        (IF(durum = 'İptal', NULL, randevu_tarihi)) STORED,
    PRIMARY KEY (id),
    UNIQUE KEY uk_randevular_doktor_saat (doktor_id, dolu_saat),
    CONSTRAINT fk_randevular_hasta  FOREIGN KEY (hasta_id)
        REFERENCES hastalar (id)  ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_randevular_doktor FOREIGN KEY (doktor_id)
        REFERENCES doktorlar (id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 5) hizmetler  (fiyat listesi)
-- aktif: 1 = randevuya eklenebilir, 0 = pasif (listede durur ama yeni randevuya eklenmez).
-- Randevuda kullanılmış bir hizmet silinemez; bunun yerine pasif yapılır.
-- ---------------------------------------------------------------------
CREATE TABLE hizmetler (
    id        INT            NOT NULL AUTO_INCREMENT,
    ad        VARCHAR(100)   NOT NULL,
    kategori  ENUM('Muayene', 'Görüntüleme', 'Dolgu ve Kanal', 'Cerrahi',
                   'Protez', 'Ortodonti', 'Diğer') NOT NULL,
    fiyat     DECIMAL(10,2)  NOT NULL,
    aktif     TINYINT(1)     NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    UNIQUE KEY uk_hizmetler_ad (ad),
    CONSTRAINT ck_hizmetler_fiyat CHECK (fiyat > 0)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 6) randevu_hizmetleri  (bir randevuda yapılan hizmetler)
-- birim_fiyat: Hizmetin, randevuya eklendiği andaki fiyatının KOPYASIDIR.
--   Fiyat listesi sonradan değişse de eski randevunun tutarı değişmez.
-- ON DELETE CASCADE (randevu_id): randevu silinince ona bağlı hizmet satırları da silinir.
-- ON DELETE RESTRICT (hizmet_id): randevuda kullanılmış hizmet silinemez.
-- uk_randevu_hizmetleri: aynı hizmet aynı randevuya iki ayrı satır olarak eklenmez (adet kullanılır).
-- ---------------------------------------------------------------------
CREATE TABLE randevu_hizmetleri (
    id           INT            NOT NULL AUTO_INCREMENT,
    randevu_id   INT            NOT NULL,
    hizmet_id    INT            NOT NULL,
    adet         INT            NOT NULL DEFAULT 1,
    birim_fiyat  DECIMAL(10,2)  NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uk_randevu_hizmetleri (randevu_id, hizmet_id),
    CONSTRAINT ck_randevu_hizmetleri_adet CHECK (adet > 0),
    CONSTRAINT fk_randevu_hizmetleri_randevu FOREIGN KEY (randevu_id)
        REFERENCES randevular (id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_randevu_hizmetleri_hizmet FOREIGN KEY (hizmet_id)
        REFERENCES hizmetler (id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Örnek kayıtlar (kişiler ve TC numaraları uydurmadır, ama TC algoritmasına uygundur)
-- ---------------------------------------------------------------------
INSERT INTO branslar (ad) VALUES
('Genel Diş Hekimliği'),        -- 1
('Ortodonti'),                  -- 2
('Pedodonti'),                  -- 3
('Endodonti'),                  -- 4
('Periodontoloji'),             -- 5
('Protetik Diş Tedavisi'),      -- 6
('Ağız Diş ve Çene Cerrahisi'); -- 7

INSERT INTO hastalar (tc_kimlik_no, ad, soyad, telefon, dogum_tarihi, cinsiyet, notlar) VALUES
('10000000146', 'Ayşe',   'Yılmaz', '05321234567', '1995-04-12', 'Kadın', 'Penisilin alerjisi var.'),
('12345678950', 'Mehmet', 'Kaya',   '05339876543', '1988-11-03', 'Erkek', 'Yüksek tansiyon; her gün tansiyon ilacı kullanıyor.'),
('23456789138', 'Zeynep', 'Demir',  '05441112233', '2001-07-25', 'Kadın', ''),
('34567891238', 'Ali',    'Çelik',  '05054445566', '1975-01-30', 'Erkek', 'Tip 2 diyabet. Kan sulandırıcı ilaç kullanıyor; çekimden önce doktoruna danışılmalı.'),
('45678912316', 'Elif',   'Şahin',  '05557778899', '2010-09-18', 'Belirtilmemiş', '');

INSERT INTO doktorlar (ad, soyad, brans_id, telefon) VALUES
('Selin', 'Arslan', 2, '05301112233'),   -- 1 Ortodonti
('Burak', 'Öztürk', 7, '05312223344'),   -- 2 Ağız Diş ve Çene Cerrahisi
('Deniz', 'Koç',    3, '05323334455'),   -- 3 Pedodonti
('Kerem', 'Aydın',  2, '05334445566'),   -- 4 Ortodonti
('Gizem', 'Yurt',   1, '05345556677'),   -- 5 Genel Diş Hekimliği
('Can',   'Erdem',  1, '05356667788');   -- 6 Genel Diş Hekimliği

-- 6. satır iptal edilmiş bir randevudur ve 1. satırla aynı doktor ve saattedir:
-- iptal edilen randevunun saati boş sayıldığı için bu kayda izin verilir.
INSERT INTO randevular (hasta_id, doktor_id, randevu_tarihi, aciklama, durum) VALUES
(1, 1, '2027-07-12 09:00:00', 'Tel kontrolü',            'Bekliyor'),
(2, 2, '2027-07-12 10:30:00', 'Yirmilik diş çekimi',     'Bekliyor'),
(3, 5, '2027-07-13 14:00:00', 'İlk muayene',             'Bekliyor'),
(5, 3, '2027-08-03 11:00:00', 'Dolgu',                   'Bekliyor'),
(4, 6, '2027-09-15 15:30:00', 'Kanal tedavisi kontrolü', 'Bekliyor'),
(3, 1, '2027-07-12 09:00:00', 'Hasta gelemeyeceğini bildirdi', 'İptal');

-- Fiyatlar: Türk Dişhekimleri Birliği (TDB) 2026 Yılı Rehber Tarife Kitapçığı, KDV dahil (%10), TL.
-- Parantez içindeki numara tarifedeki kalem numarasıdır.
INSERT INTO hizmetler (ad, kategori, fiyat) VALUES
('Diş hekimi muayenesi',                'Muayene',        1650.00),  --  1 (1-1)
('Uzman diş hekimi muayenesi',          'Muayene',        2035.00),  --  2 (1-2)
('Panoramik röntgen',                   'Görüntüleme',    2040.00),  --  3 (1-18)
('Periapikal röntgen',                  'Görüntüleme',     830.00),  --  4 (1-14)
('Diş çekimi',                          'Cerrahi',        2475.00),  --  5 (5-1)
('Komplikasyonlu diş çekimi',           'Cerrahi',        4950.00),  --  6 (5-2)
('Gömülü diş operasyonu',               'Cerrahi',        7975.00),  --  7 (5-3)
('Kompozit dolgu (bir yüzlü)',          'Dolgu ve Kanal', 3375.00),  --  8 (2-4)
('Kompozit dolgu (iki yüzlü)',          'Dolgu ve Kanal', 4235.00),  --  9 (2-5)
('Kompozit dolgu (üç yüzlü)',           'Dolgu ve Kanal', 5300.00),  -- 10 (2-6)
('Kanal tedavisi (tek kanal)',          'Dolgu ve Kanal', 4610.00),  -- 11 (2-27)
('Kanal tedavisi (iki kanal)',          'Dolgu ve Kanal', 7220.00),  -- 12 (2-28)
('Kanal tedavisi (üç kanal)',           'Dolgu ve Kanal', 10350.00), -- 13 (2-29)
('Zirkonyum kron',                      'Protez',         13750.00), -- 14 (4-51)
('İmplant cerrahisi (implant hariç)',   'Cerrahi',        22440.00), -- 15 (5-34)
('Gece plağı (yumuşak)',                'Protez',         5885.00),  -- 16 (4-17)
('Ortodontik tedavi (Angle Sınıf I)',   'Ortodonti',      40910.00), -- 17 (7-10)
('Diş taşı temizliği (tek çene)',       'Diğer',          3300.00),  -- 18 (6-1)
('Fissür örtücü (tek diş)',             'Diğer',          1445.00),  -- 19 (3-2)
('Diş beyazlatma (tek çene, malzeme hariç)', 'Diğer',     11935.00); -- 20 (2-47)

-- Örnek randevulara bağlı hizmetler. birim_fiyat, eklendiği andaki fiyatın kopyasıdır.
-- 6. randevu iptal edildiği için ona hizmet bağlanmadı.
INSERT INTO randevu_hizmetleri (randevu_id, hizmet_id, adet, birim_fiyat) VALUES
(1,  2, 1,  2035.00),   -- Ayşe: uzman muayenesi                      =  2.035,00
(2,  7, 1,  7975.00),   -- Mehmet: gömülü diş operasyonu
(2,  3, 1,  2040.00),   --         + panoramik röntgen                = 10.015,00
(3,  1, 1,  1650.00),   -- Zeynep: muayene
(3,  4, 2,   830.00),   --         + 2 periapikal röntgen             =  3.310,00
(4,  8, 2,  3375.00),   -- Elif: 2 kompozit dolgu (bir yüzlü)
(4, 19, 2,  1445.00),   --       + 2 fissür örtücü                    =  9.640,00
(5,  4, 1,   830.00),   -- Ali: periapikal röntgen
(5, 11, 1,  4610.00);   --      + kanal tedavisi (tek kanal)          =  5.440,00
