-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- 主機： mariadb
-- 產生時間： 2024 年 07 月 27 日 04:48
-- 伺服器版本： 11.4.2-MariaDB-ubu2404
-- PHP 版本： 8.2.20

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- 資料庫： `RTWatchM`
--
CREATE DATABASE IF NOT EXISTS `RTWatchM` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_uca1400_ai_ci;
USE `RTWatchM`;

-- --------------------------------------------------------

--
-- 資料表結構 `MemberRecord`
--

CREATE TABLE `MemberRecord` (
  `Id` varchar(32) NOT NULL COMMENT 'MD5(CardId,GroupNo)',
  `CardId` varchar(20) NOT NULL,
  `GroupNo` varchar(20) NOT NULL,
  `IdNumber` varchar(20) DEFAULT NULL,
  `JoinTimestamp` bigint(20) NOT NULL,
  `Name` varchar(50) DEFAULT NULL,
  `Sex` int(3) NOT NULL DEFAULT 2 COMMENT '0:Female,1:Male,2:Unknown',
  `Birthday` varchar(10) DEFAULT NULL,
  `Height` float DEFAULT NULL,
  `CreateTimestamp` bigint(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- 資料表結構 `Setting`
--

CREATE TABLE `Setting` (
  `GroupNo` varchar(20) NOT NULL,
  `PageTimeout` int(11) NOT NULL COMMENT '返回首頁的 Timeout ms',
  `LicenseDescription` text NOT NULL,
  `CreateTimestamp` bigint(13) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- 資料表結構 `VitalSignDetails`
--

CREATE TABLE `VitalSignDetails` (
  `Id` varchar(32) NOT NULL,
  `Key` varchar(4) NOT NULL COMMENT '0001=收縮壓,0002=舒張壓,0003=脈博,0004=呼吸,0005=體溫,0006=體重,0007=BMI,0008=身體,0016=血糖,0019=血氧,0031=體溫類型,0032=量測模式,B001=0:一般人|2:運動員(Tanita),B002=0:女性|1:男性(Tanita),B003=年紀(Tanita),B004=身高(Tanita),B005=體重(Tanita),B006=淨重(Tanita),B007=體脂率(Tanita),B008=體脂肪重量(Tanita),B009=除脂肪重量(Tanita),B010=肌肉重量(Tanita),B011=未知(Tanita),B012=骨頭重量(Tanita),B013=水重量(Tanita),B014=水重率(Tanita),B015=BMI(Tanita),B016=理想體重(Tanita),B017=肥胖程度(Tanita),B018=內臟脂肪指數(Tanita),B019=新陳代謝(kj)(Tanita),B020=新陳代謝(KCal)(Tanita),B021=測理想體脂肪率(Tanita),B022=體內年齡(Tanita),B023=生物阻抗值(6.25Khz)(Tanita),B024=未知(Tanita),B025=生物阻抗值(50Khz),B026=未知(Tanita),B027=未知(Tanita)',
  `Value` varchar(10) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- 資料表結構 `VitalSignRecord`
--

CREATE TABLE `VitalSignRecord` (
  `Id` varchar(32) NOT NULL COMMENT 'MD5(CardId,GroupNo,MeasureTimestamp)',
  `CardId` varchar(20) NOT NULL,
  `GroupNo` varchar(20) NOT NULL,
  `MeasureTimestamp` bigint(20) NOT NULL,
  `VitalSignType` int(11) NOT NULL COMMENT '0=血壓, 1=血糖, 2=Tanita',
  `MacAddress` varchar(16) NOT NULL,
  `CreateTimestamp` bigint(20) NOT NULL,
  `UploadState` int(3) NOT NULL DEFAULT 9 COMMENT '8:上傳成功,9:未上傳, 7:上傳失敗'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- 已傾印資料表的索引
--

--
-- 資料表索引 `MemberRecord`
--
ALTER TABLE `MemberRecord`
  ADD PRIMARY KEY (`Id`);

--
-- 資料表索引 `Setting`
--
ALTER TABLE `Setting`
  ADD PRIMARY KEY (`GroupNo`);

--
-- 資料表索引 `VitalSignDetails`
--
ALTER TABLE `VitalSignDetails`
  ADD PRIMARY KEY (`Id`,`Key`);

--
-- 資料表索引 `VitalSignRecord`
--
ALTER TABLE `VitalSignRecord`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `MebmerRecord` (`CardId`);

--
-- 已傾印資料表的限制式
--

--
-- 資料表的限制式 `VitalSignDetails`
--
ALTER TABLE `VitalSignDetails`
  ADD CONSTRAINT `VitalSignData` FOREIGN KEY (`Id`) REFERENCES `VitalSignRecord` (`Id`);

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
