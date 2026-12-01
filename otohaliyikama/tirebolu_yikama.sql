-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Anamakine: 127.0.0.1:3307
-- Üretim Zamanı: 01 Ara 2026, 22:05:52
-- Sunucu sürümü: 11.4.9-MariaDB
-- PHP Sürümü: 8.3.28

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Veritabanı: `tirebolu_yikama`
--

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `hali_yikama`
--

DROP TABLE IF EXISTS `hali_yikama`;
CREATE TABLE IF NOT EXISTS `hali_yikama` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `musteri_id` int(11) DEFAULT NULL,
  `hali_turu` varchar(50) DEFAULT NULL,
  `adet` int(11) DEFAULT 1,
  `metrekare` decimal(6,2) NOT NULL,
  `birim_fiyat` decimal(10,2) NOT NULL,
  `toplam_tutar` decimal(10,2) NOT NULL,
  `durum` varchar(30) DEFAULT 'Alındı',
  `alim_tarihi` datetime DEFAULT current_timestamp(),
  `teslim_tarihi` datetime DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `musteri_id` (`musteri_id`)
) ENGINE=MyISAM AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `kullanicilar`
--

DROP TABLE IF EXISTS `kullanicilar`;
CREATE TABLE IF NOT EXISTS `kullanicilar` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `kullanici_adi` varchar(50) NOT NULL,
  `sifre` varchar(64) NOT NULL,
  `ad_soyad` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `kullanici_adi` (`kullanici_adi`)
) ENGINE=MyISAM AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

--
-- Tablo döküm verisi `kullanicilar`
--

INSERT INTO `kullanicilar` (`id`, `kullanici_adi`, `sifre`, `ad_soyad`) VALUES
(1, 'admin', '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 'Tirebolu Yıkama Yetkilisi');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `musteriler`
--

DROP TABLE IF EXISTS `musteriler`;
CREATE TABLE IF NOT EXISTS `musteriler` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `ad_soyad` varchar(100) NOT NULL,
  `telefon` varchar(20) DEFAULT NULL,
  `adres` text DEFAULT NULL,
  `kayit_tarihi` datetime DEFAULT current_timestamp(),
  `sifre` varchar(64) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

--
-- Tablo döküm verisi `musteriler`
--

INSERT INTO `musteriler` (`id`, `ad_soyad`, `telefon`, `adres`, `kayit_tarihi`, `sifre`) VALUES
(1, 'gökdeniz genç', '1234567890', 'ordu fatsa şerefiye no 7', '2026-12-02 00:11:33', '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4'),
(2, 'alper kandil', '123456789', 'trabzon beşikdüzü', '2026-12-02 00:53:17', 'ef797c8118f02dfb649607dd5d3f8c7623048c9c063d532cc95c5ed7a898a64f'),
(3, 'burak yeniyol', '5555555555', 'ordu fatsa kurtuluş', '2026-12-02 00:54:56', '5994471abb01112afcc18159f6cc74b4f511b99806da59b3caf5a9c173cacfc5');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `oto_yikama`
--

DROP TABLE IF EXISTS `oto_yikama`;
CREATE TABLE IF NOT EXISTS `oto_yikama` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `musteri_id` int(11) DEFAULT NULL,
  `plaka` varchar(20) NOT NULL,
  `arac_tipi` varchar(50) DEFAULT NULL,
  `hizmet_turu` varchar(100) DEFAULT NULL,
  `ucret` decimal(10,2) NOT NULL,
  `durum` varchar(30) DEFAULT 'Bekliyor',
  `tarih` datetime DEFAULT current_timestamp(),
  PRIMARY KEY (`id`),
  KEY `musteri_id` (`musteri_id`)
) ENGINE=MyISAM AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

--
-- Tablo döküm verisi `oto_yikama`
--

INSERT INTO `oto_yikama` (`id`, `musteri_id`, `plaka`, `arac_tipi`, `hizmet_turu`, `ucret`, `durum`, `tarih`) VALUES
(2, 3, '52 AEC 902', 'Hafif Ticari', 'Pasta Cila', 3000.00, 'Teslim Edildi', '2026-12-02 00:55:16');
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
