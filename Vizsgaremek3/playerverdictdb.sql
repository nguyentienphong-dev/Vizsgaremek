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