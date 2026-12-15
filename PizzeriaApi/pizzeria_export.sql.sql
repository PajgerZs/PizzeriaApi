-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1
-- Létrehozás ideje: 2026. Dec 15. 17:23
-- Kiszolgáló verziója: 10.4.32-MariaDB
-- PHP verzió: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `pizzeria`
--
CREATE DATABASE IF NOT EXISTS `pizzeria` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;
USE `pizzeria`;

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `categories`
--

DROP TABLE IF EXISTS `categories`;
CREATE TABLE IF NOT EXISTS `categories` (
  `Id` char(36) NOT NULL,
  `Name` varchar(40) NOT NULL,
  `Description` varchar(150) NOT NULL,
  `RegTime` datetime DEFAULT current_timestamp(),
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `categories`
--

INSERT INTO `categories` (`Id`, `Name`, `Description`, `RegTime`) VALUES
('6afff9fd-23d6-542c-9b01-0b38f3f5e2d0', 'Különleges', 'Házi specialitások', '2026-06-25 07:17:31'),
('6ff7bcb2-fd60-525b-9dfa-dfc26ed23992', 'Húsos', 'Sonkás, szalámis, csirkés pizzák', '2026-05-02 07:09:42'),
('c58a3696-1061-50ff-80e3-e514c6dd8695', 'Vegetáriánus', 'Hús nélküli finomságok', '2026-10-16 19:47:23'),
('d03550cf-c079-5641-8bf4-78b58bb9ca0d', 'Klasszikus', 'Az olasz alapok', '2026-10-27 08:31:48');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `pizzas`
--

DROP TABLE IF EXISTS `pizzas`;
CREATE TABLE IF NOT EXISTS `pizzas` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Price` int(11) NOT NULL,
  `SizeCm` int(11) NOT NULL,
  `PrepMinutes` int(11) NOT NULL,
  `RegTime` datetime DEFAULT current_timestamp(),
  `CategoryId` char(36) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_pizzas_categories` (`CategoryId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `pizzas`
--

INSERT INTO `pizzas` (`Id`, `Name`, `Price`, `SizeCm`, `PrepMinutes`, `RegTime`, `CategoryId`) VALUES
('55f9797e-f89c-11f1-817f-d0f405342e8f', 'Margherita', 2490, 32, 12, '2026-12-15 16:29:36', 'd03550cf-c079-5641-8bf4-78b58bb9ca0d'),
('55f98034-f89c-11f1-817f-d0f405342e8f', 'Songoku', 2990, 32, 15, '2026-12-15 16:29:36', '6ff7bcb2-fd60-525b-9dfa-dfc26ed23992'),
('55f9809b-f89c-11f1-817f-d0f405342e8f', 'Magyaros', 3290, 32, 18, '2026-12-15 16:29:36', '6ff7bcb2-fd60-525b-9dfa-dfc26ed23992'),
('55f980c8-f89c-11f1-817f-d0f405342e8f', 'Négysajtos', 3190, 32, 14, '2026-12-15 16:29:36', 'c58a3696-1061-50ff-80e3-e514c6dd8695'),
('55f980f1-f89c-11f1-817f-d0f405342e8f', 'Házi Specialitás', 3690, 45, 22, '2026-12-15 16:29:36', '6afff9fd-23d6-542c-9b01-0b38f3f5e2d0');

--
-- Megkötések a kiírt táblákhoz
--

--
-- Megkötések a táblához `pizzas`
--
ALTER TABLE `pizzas`
  ADD CONSTRAINT `FK_pizzas_categories` FOREIGN KEY (`CategoryId`) REFERENCES `categories` (`Id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
