
DROP DATABASE IF EXISTS playerverdictdb;
CREATE DATABASE playerverdictdb;
USE playerverdictdb;

-- =====================================
-- FEJLESZTŐK
-- =====================================

CREATE TABLE fejlesztok (
   fejlesztoId INT AUTO_INCREMENT PRIMARY KEY,
   fejlesztoNev VARCHAR(100) NOT NULL
);

CREATE TABLE kiadok (
   kiadoId INT AUTO_INCREMENT PRIMARY KEY,
   kiadoNev VARCHAR(100) NOT NULL
);

CREATE TABLE jatekok (
   jatekId INT AUTO_INCREMENT PRIMARY KEY,
   jatekNev VARCHAR(100) NOT NULL,
   jatekKepUrl VARCHAR(255),
   jatekMegjelenesiEv SMALLINT,
   fejlesztoId INT NOT NULL,
   kiadoId INT NOT NULL,
   jatekAr INT,
   jatekLeiras TEXT,
   jatekAdatUtolsoFrissiteseDatum DATETIME NOT NULL,
   FOREIGN KEY (fejlesztoId) REFERENCES fejlesztok(fejlesztoId),
   FOREIGN KEY (kiadoId) REFERENCES kiadok(kiadoId)
);

CREATE TABLE videojatekAruhazak (
   videojatekAruhazId INT AUTO_INCREMENT PRIMARY KEY,
   videojatekAruhazNev VARCHAR(100) NOT NULL
);

CREATE TABLE videojatekAruhazJatekok (
   videojatekAruhazJatekId INT AUTO_INCREMENT PRIMARY KEY,
   videojatekAruhazId INT NOT NULL,
   jatekId INT NOT NULL,
   videojatekAruhazJatekCim VARCHAR(255),
   FOREIGN KEY (videojatekAruhazId) REFERENCES videojatekAruhazak(videojatekAruhazId),
   FOREIGN KEY (jatekId) REFERENCES jatekok(jatekId)
);

CREATE TABLE kategoriak (
   kategoriaId INT AUTO_INCREMENT PRIMARY KEY,
   kategoriaNev VARCHAR(50) NOT NULL
);

CREATE TABLE jatekKategoriak (
   jatekKategoriaId INT AUTO_INCREMENT PRIMARY KEY,
   kategoriaId INT NOT NULL,
   jatekId INT NOT NULL,
   FOREIGN KEY (kategoriaId) REFERENCES kategoriak(kategoriaId),
   FOREIGN KEY (jatekId) REFERENCES jatekok(jatekId)
);

CREATE TABLE felhasznalok (
   felhasznaloId INT AUTO_INCREMENT PRIMARY KEY,
   felhasznaloNev VARCHAR(50) NOT NULL,
   felhasznaloJelszo VARCHAR(50) NOT NULL,
   felhasznaloProfilKepUrl VARCHAR(250),
   felhasznaloEmail VARCHAR(250) NOT NULL,
   felhasznaloLetrehozasDatum DATETIME NOT NULL
);

CREATE TABLE felhasznaloJatekErtekelesek (
   felhasznaloJatekErtekelesId INT AUTO_INCREMENT PRIMARY KEY,
   felhasznaloId INT NOT NULL,
   jatekId INT NOT NULL,
   ertekeles VARCHAR(500),
   ertekelesSzam INT,
   ertekelesDatum DATETIME NOT NULL,
   FOREIGN KEY (felhasznaloId) REFERENCES felhasznalok(felhasznaloId),
   FOREIGN KEY (jatekId) REFERENCES jatekok(jatekId)
);

-- =====================================
-- FEJLESZTŐK
-- =====================================

INSERT INTO fejlesztok (fejlesztoNev) VALUES
('Paradox Development Studio'),
('Creative Assembly'),
('Firaxis Games'),
('Slitherine Software'),
('Hooded Horse'),
('Mohawk Games'),
('Amplitude Studios'),
('King Art Games'),
('Triumph Studios'),
('Petroglyph Games');

-- =====================================
-- KIADÓK
-- =====================================

INSERT INTO kiadok (kiadoNev) VALUES
('Paradox Interactive'),
('SEGA'),
('2K Games'),
('Slitherine Ltd.'),
('Hooded Horse'),
('Mohawk Games'),
('Amplitude Studios'),
('THQ Nordic'),
('Petroglyph Games');

-- =====================================
-- JÁTÉKOK
-- =====================================

INSERT INTO jatekok
(jatekNev, jatekKepUrl, jatekMegjelenesiEv, fejlesztoId, kiadoId, jatekAr, jatekLeiras, jatekAdatUtolsoFrissiteseDatum)
VALUES

('Crusader Kings III',
'https://images.igdb.com/igdb/image/upload/t_cover_big/co2f5v.jpg',
2020, 1, 1, 18000,
'Középkori dinasztiaépítő grand strategy játék. A játékos egy uralkodócsaládot irányít, diplomáciával, háborúkkal és politikai intrikákkal.',
'2026-11-29 12:00:00'),

('Europa Universalis IV',
'https://images.igdb.com/igdb/image/upload/t_cover_big/co1w6v.jpg',
2013, 1, 1, 12000,
'Történelmi grand strategy játék, amelyben egy nemzetet irányíthatunk a felfedezések korától a modern kor előtti időszakig.',
'2026-11-29 12:00:00'),

('Hearts of Iron IV',
'https://images.igdb.com/igdb/image/upload/t_cover_big/co1w6w.jpg',
2016, 1, 1, 14000,
'A második világháború idején játszódó katonai nagystratégiai játék. Hadműveletek, diplomácia, ipar és hadseregfejlesztés.',
'2026-11-29 12:00:00'),

('Victoria 3',
'https://images.igdb.com/igdb/image/upload/t_cover_big/co4l0j.jpg',
2022, 1, 1, 16000,
'A 19. században játszódó gazdasági és politikai grand strategy játék. Az iparosítás és a társadalmi változások állnak a középpontban.',
'2026-11-29 12:00:00'),

('Stellaris',
'https://images.igdb.com/igdb/image/upload/t_cover_big/co1w6x.jpg',
2016, 1, 1, 14000,
'Űrbeli grand strategy játék, amelyben saját galaktikus birodalmat építhetünk és fedezhetünk fel.',
'2026-11-29 12:00:00'),

('Imperator: Rome',
NULL,
2019, 1, 1, 9000,
'Az ókori világban játszódó nagystratégiai játék, amelyben birodalmakat, városokat és hadseregeket irányíthatunk.',
'2026-11-29 12:00:00'),

('Total War: Rome II',
'https://images.igdb.com/igdb/image/upload/t_cover_big/co1t8c.jpg',
2013, 2, 2, 10000,
'Történelmi stratégiai játék, amelyben az ókori civilizációkat irányíthatjuk körökre osztott birodalmi térképen és valós idejű csatákban.',
'2026-11-29 12:00:00'),

('Total War: Warhammer III',
'https://images.igdb.com/igdb/image/upload/t_cover_big/co3w8c.jpg',
2022, 2, 2, 18000,
'Fantasy stratégiai játék hatalmas birodalmakkal, legendás hősökkel és nagyszabású valós idejű csatákkal.',
'2026-11-29 12:00:00'),

('Civilization VI',
'https://images.igdb.com/igdb/image/upload/t_cover_big/co1t9f.jpg',
2016, 3, 3, 12000,
'Körökre osztott 4X stratégiai játék, amelyben egy civilizációt vezethetünk a történelem során.',
'2026-11-29 12:00:00'),

('Old World',
NULL,
2022, 6, 6, 13000,
'Történelmi 4X stratégiai játék, amelyben dinasztiákat, birodalmakat és politikai kapcsolatokat irányíthatunk.',
'2026-11-29 12:00:00'),

('Age of Wonders 4',
NULL,
2023, 9, 8, 16000,
'Fantasy 4X stratégiai játék birodalomépítéssel, varázslattal és körökre osztott taktikai csatákkal.',
'2026-11-29 12:00:00'),

('Endless Space 2',
NULL,
2017, 7, 7, 11000,
'Űrbeli 4X stratégiai játék, amelyben különböző civilizációk versengenek a galaxis uralmáért.',
'2026-11-29 12:00:00'),

('Distant Worlds 2',
NULL,
2022, 4, 4, 15000,
'Komplex űrstratégiai játék hatalmas galaxisokkal, diplomáciával, kereskedelemmel és háborúval.',
'2026-11-29 12:00:00'),

('Shadow Empire',
NULL,
2020, 4, 4, 11000,
'Komplex, posztapokaliptikus, körökre osztott stratégiai játék katonai és gazdasági menedzsmenttel.',
'2026-11-29 12:00:00'),

('Manor Lords',
NULL,
2024, 5, 5, 14000,
'Középkori városépítő és stratégiai játék gazdasági menedzsmenttel, területfoglalással és valós idejű csatákkal.',
'2026-11-29 12:00:00');

-- =====================================
-- VIDEÓJÁTÉK ÁRUHÁZAK
-- =====================================

INSERT INTO videojatekAruhazak (videojatekAruhazNev) VALUES
('Steam'),
('GOG'),
('Epic Games Store'),
('Microsoft Store'),
('Humble Store');

-- =====================================
-- JÁTÉKOK ÉS ÁRUHÁZAK KAPCSOLATA
-- =====================================

INSERT INTO videojatekAruhazJatekok
(videojatekAruhazId, jatekId, videojatekAruhazJatekCim)
VALUES
(1, 1, 'https://store.steampowered.com/app/1158310/'),
(1, 2, 'https://store.steampowered.com/app/236850/'),
(1, 3, 'https://store.steampowered.com/app/394360/'),
(1, 4, 'https://store.steampowered.com/app/529340/'),
(1, 5, 'https://store.steampowered.com/app/281990/'),
(1, 6, 'https://store.steampowered.com/app/859580/'),
(1, 7, 'https://store.steampowered.com/app/214950/'),
(1, 8, 'https://store.steampowered.com/app/1142710/'),
(1, 9, 'https://store.steampowered.com/app/289070/'),
(1, 10, 'https://store.steampowered.com/app/597180/'),
(1, 11, 'https://store.steampowered.com/app/1669000/'),
(1, 12, 'https://store.steampowered.com/app/65980/'),
(1, 13, 'https://store.steampowered.com/app/1531540/'),
(1, 14, 'https://store.steampowered.com/app/1154840/'),
(1, 15, 'https://store.steampowered.com/app/1363080/'),

(2, 1, 'https://www.gog.com/'),
(2, 2, 'https://www.gog.com/'),
(3, 9, 'https://store.epicgames.com/'),
(4, 9, 'https://www.xbox.com/'),
(5, 3, 'https://www.humblebundle.com/');

-- =====================================
-- KATEGÓRIÁK
-- =====================================

INSERT INTO kategoriak (kategoriaNev) VALUES
('Grand Strategy'),
('4X stratégia'),
('Történelmi stratégia'),
('Katonai stratégia'),
('Gazdasági stratégia'),
('Politikai stratégia'),
('Űrstratégia'),
('Fantasy stratégia'),
('Városépítés'),
('Körökre osztott stratégia');

-- =====================================
-- JÁTÉK-KATEGÓRIA KAPCSOLATOK
-- =====================================

INSERT INTO jatekKategoriak (kategoriaId, jatekId) VALUES

-- Crusader Kings III
(1,1), (3,1), (6,1),

-- Europa Universalis IV
(1,2), (3,2), (6,2),

-- Hearts of Iron IV
(1,3), (3,3), (4,3),

-- Victoria 3
(1,4), (3,4), (5,4), (6,4),

-- Stellaris
(1,5), (2,5), (7,5),

-- Imperator Rome
(1,6), (3,6), (4,6),

-- Total War Rome II
(3,7), (4,7), (10,7),

-- Total War Warhammer III
(4,8), (8,8),

-- Civilization VI
(2,9), (3,9), (10,9),

-- Old World
(2,10), (3,10), (6,10), (10,10),

-- Age of Wonders 4
(2,11), (8,11), (10,11),

-- Endless Space 2
(2,12), (7,12), (10,12),

-- Distant Worlds 2
(1,13), (2,13), (7,13),

-- Shadow Empire
(2,14), (4,14), (10,14),

-- Manor Lords
(3,15), (5,15), (9,15);

-- =====================================
-- FELHASZNÁLÓK
-- =====================================

INSERT INTO felhasznalok
(felhasznaloNev, felhasznaloJelszo, felhasznaloProfilKepUrl, felhasznaloEmail, felhasznaloLetrehozasDatum)
VALUES
('GrandStrategist', 'demo_hash_01', 'https://i.pravatar.cc/150?img=1', 'grand@example.com', '2025-01-10 10:00:00'),
('EmpireBuilder', 'demo_hash_02', 'https://i.pravatar.cc/150?img=2', 'empire@example.com', '2025-02-15 12:00:00'),
('HistoryFan', 'demo_hash_03', 'https://i.pravatar.cc/150?img=3', 'history@example.com', '2025-03-20 14:00:00'),
('SpaceCommander', 'demo_hash_04', 'https://i.pravatar.cc/150?img=4', 'space@example.com', '2025-04-05 09:00:00'),
('WarMaster', 'demo_hash_05', 'https://i.pravatar.cc/150?img=5', 'war@example.com', '2025-05-12 16:00:00'),
('RulerOfWorld', 'demo_hash_06', 'https://i.pravatar.cc/150?img=6', 'ruler@example.com', '2025-06-18 11:00:00'),
('StrategyKing', 'demo_hash_07', 'https://i.pravatar.cc/150?img=7', 'strategy@example.com', '2025-07-22 13:00:00'),
('Diplomat', 'demo_hash_08', 'https://i.pravatar.cc/150?img=8', 'diplomat@example.com', '2025-08-30 18:00:00'),
('Conqueror', 'demo_hash_09', 'https://i.pravatar.cc/150?img=9', 'conqueror@example.com', '2025-09-14 08:00:00'),
('TacticalMind', 'demo_hash_10', 'https://i.pravatar.cc/150?img=10', 'tactical@example.com', '2025-10-01 20:00:00');

-- =====================================
-- ÉRTÉKELÉSEK
-- =====================================

INSERT INTO felhasznaloJatekErtekelesek
(felhasznaloId, jatekId, ertekeles, ertekelesSzam, ertekelesDatum)
VALUES

(1, 1, 'Fantasztikus középkori szerepjáték és dinasztiaszimulátor. Rengeteg lehetőség.', 10, '2025-01-15 12:00:00'),
(2, 1, 'Nagyon jó játék, de kezdőknek nehéz lehet.', 9, '2025-02-20 14:30:00'),
(3, 1, 'A politikai rendszer különösen jól sikerült.', 9, '2025-03-10 16:00:00'),

(4, 2, 'A történelem és a stratégia tökéletes kombinációja.', 10, '2025-04-12 10:15:00'),
(5, 2, 'Rengeteg tartalom és újrajátszhatóság.', 9, '2025-05-18 11:00:00'),
(6, 2, 'A diplomáciai lehetőségek fantasztikusak.', 10, '2025-06-22 13:45:00'),

(7, 3, 'A második világháborús stratégiai játékok királya.', 10, '2025-07-05 15:30:00'),
(8, 3, 'Komplex hadseregirányítás és gazdaság.', 9, '2025-08-11 17:20:00'),
(9, 3, 'Nagyon sok idő kell a megtanulásához.', 8, '2025-09-16 19:00:00'),

(10, 4, 'Kiváló gazdasági szimuláció.', 9, '2025-10-20 12:30:00'),
(1, 4, 'A társadalmi és politikai rendszer nagyon érdekes.', 9, '2025-11-01 14:00:00'),

(2, 5, 'Az egyik legjobb űrstratégiai játék.', 10, '2025-11-05 16:30:00'),
(3, 5, 'Hihetetlenül sok lehetőség és változatosság.', 10, '2025-11-10 18:45:00'),

(4, 6, 'Nagyon érdekes történelmi korszakot dolgoz fel.', 8, '2025-11-15 20:00:00'),
(5, 7, 'A csaták és a birodalomépítés kiváló kombinációja.', 9, '2025-11-20 21:15:00'),

(6, 8, 'Látványos fantasy csaták és rengeteg frakció.', 10, '2025-11-21 12:00:00'),
(7, 9, 'Nagyszerű körökre osztott stratégia.', 10, '2025-11-22 13:00:00'),
(8, 10, 'Nagyon jó történelmi stratégiai játék.', 9, '2025-11-23 14:00:00'),

(9, 11, 'A fantasy világ és a birodalomépítés nagyon jó.', 9, '2025-11-24 15:00:00'),
(10, 12, 'Remek űrbeli 4X játék.', 9, '2025-11-25 16:00:00'),

(1, 13, 'Rendkívül részletes galaxis-szimuláció.', 10, '2025-11-26 17:00:00'),
(2, 14, 'Nagyon komplex katonai stratégia.', 9, '2025-11-27 18:00:00'),
(3, 15, 'Hangulatos középkori városépítés.', 9, '2025-11-28 19:00:00'),

(4, 1, 'Sok száz órát bele lehet tenni.', 10, '2025-11-29 10:00:00'),
(5, 2, 'A kedvenc Paradox játékom.', 10, '2025-11-29 11:00:00'),
(6, 3, 'Kiváló történelmi stratégia.', 9, '2025-11-29 12:00:00'),
(7, 4, 'A gazdasági mechanikák nagyon részletesek.', 8, '2025-11-29 13:00:00'),
(8, 5, 'A galaxis felfedezése mindig izgalmas.', 10, '2025-11-29 14:00:00'),
(9, 9, 'Klasszikus 4X stratégia.', 9, '2025-11-29 15:00:00'),
(10, 11, 'Nagyon szórakoztató fantasy stratégia.', 9, '2025-11-29 16:00:00');

-- =====================================
-- ELLENŐRZŐ LEKÉRDEZÉSEK
-- =====================================

-- Játékok és fejlesztőik
SELECT
    j.jatekNev,
    f.fejlesztoNev,
    k.kiadoNev,
    j.jatekMegjelenesiEv,
    j.jatekAr
FROM jatekok j
JOIN fejlesztok f ON j.fejlesztoId = f.fejlesztoId
JOIN kiadok k ON j.kiadoId = k.kiadoId;

-- Játékok átlagos értékelése
SELECT
    j.jatekNev,
    COUNT(e.felhasznaloJatekErtekelesId) AS ertekelesekSzama,
    ROUND(AVG(e.ertekelesSzam), 2) AS atlagErtekeles
FROM jatekok j
LEFT JOIN felhasznaloJatekErtekelesek e
    ON j.jatekId = e.jatekId
GROUP BY j.jatekId, j.jatekNev
ORDER BY atlagErtekeles DESC;

-- Játékok kategóriái
SELECT
    j.jatekNev,
    GROUP_CONCAT(k.kategoriaNev SEPARATOR ', ') AS kategoriak
FROM jatekok j
JOIN jatekKategoriak jk ON j.jatekId = jk.jatekId
JOIN kategoriak k ON jk.kategoriaId = k.kategoriaId
GROUP BY j.jatekId, j.jatekNev;

-- Felhasználói értékelések
SELECT
    f.felhasznaloNev,
    j.jatekNev,
    e.ertekeles,
    e.ertekelesSzam,
    e.ertekelesDatum
FROM felhasznaloJatekErtekelesek e
JOIN felhasznalok f ON e.felhasznaloId = f.felhasznaloId
JOIN jatekok j ON e.jatekId = j.jatekId
ORDER BY e.ertekelesDatum DESC;
