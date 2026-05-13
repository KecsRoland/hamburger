-- MySqlBackup.NET 2.6.5.0
-- Dump Time: 2025-12-12 11:15:17
-- --------------------------------------
-- Server version 10.4.32-MariaDB mariadb.org binary distribution


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- 
-- Definition of hamburger
-- 

DROP TABLE IF EXISTS `hamburger`;
CREATE TABLE IF NOT EXISTS `hamburger` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `Nev` text NOT NULL,
  `Ar` double NOT NULL,
  `HusegPont` int(11) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Nev` (`Nev`) USING HASH
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

-- 
-- Dumping data for table hamburger
-- 

/*!40000 ALTER TABLE `hamburger` DISABLE KEYS */;
INSERT INTO `hamburger`(`Id`,`Nev`,`Ar`,`HusegPont`) VALUES(1,'Herkentyűburger',1590,10),(2,'Dupla Herkentyűburger',1990,15),(3,'Sajtbacon Deluxe',2490,20),(4,'Vegán Burger',1790,12),(5,'Tojásos Classic',1890,14);
/*!40000 ALTER TABLE `hamburger` ENABLE KEYS */;

-- 
-- Definition of herkentyuburger
-- 

DROP TABLE IF EXISTS `herkentyuburger`;
CREATE TABLE IF NOT EXISTS `herkentyuburger` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `HamburgerId` int(11) NOT NULL,
  `OsszetevoId` int(11) NOT NULL,
  `Mennyiseg` double NOT NULL,
  `MennyisegiEgyseg` varchar(16) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `HamburgerId` (`HamburgerId`),
  KEY `OsszetevoId` (`OsszetevoId`),
  CONSTRAINT `herkentyuburger_ibfk_1` FOREIGN KEY (`OsszetevoId`) REFERENCES `osszetevok` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `herkentyuburger_ibfk_2` FOREIGN KEY (`HamburgerId`) REFERENCES `hamburger` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=28 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

-- 
-- Dumping data for table herkentyuburger
-- 

/*!40000 ALTER TABLE `herkentyuburger` DISABLE KEYS */;
INSERT INTO `herkentyuburger`(`Id`,`HamburgerId`,`OsszetevoId`,`Mennyiseg`,`MennyisegiEgyseg`) VALUES(1,1,1,2,'fél'),(2,1,2,1,'db'),(3,1,3,1,'szelet'),(4,1,8,1,'adag'),(5,1,5,1,'levél'),(6,1,6,3,'karika'),(7,1,7,2,'karika'),(8,2,1,2,'fél'),(9,2,2,2,'db'),(10,2,3,2,'szelet'),(11,2,8,1,'adag'),(12,2,5,1,'levél'),(13,3,1,2,'fél'),(14,3,2,2,'db'),(15,3,3,2,'szelet'),(16,3,9,2,'szelet'),(17,3,8,1,'adag'),(18,4,1,2,'fél'),(19,4,5,2,'levél'),(20,4,4,2,'szelet'),(21,4,6,3,'karika'),(22,4,8,1,'adag'),(23,5,1,2,'fél'),(24,5,2,1,'db'),(25,5,3,1,'szelet'),(26,5,10,1,'db'),(27,5,8,1,'adag');
/*!40000 ALTER TABLE `herkentyuburger` ENABLE KEYS */;

-- 
-- Definition of jogok
-- 

DROP TABLE IF EXISTS `jogok`;
CREATE TABLE IF NOT EXISTS `jogok` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `Szint` int(1) NOT NULL,
  `Nev` varchar(64) NOT NULL,
  `Leiras` varchar(100) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Szint` (`Szint`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table jogok
-- 

/*!40000 ALTER TABLE `jogok` DISABLE KEYS */;
INSERT INTO `jogok`(`Id`,`Szint`,`Nev`,`Leiras`) VALUES(1,9,'Admin','Adminisztrátori szint'),(2,1,'Netes regisztráció szintje','Nincs');
/*!40000 ALTER TABLE `jogok` ENABLE KEYS */;

-- 
-- Definition of osszetevok
-- 

DROP TABLE IF EXISTS `osszetevok`;
CREATE TABLE IF NOT EXISTS `osszetevok` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `Nev` varchar(64) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Nev` (`Nev`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

-- 
-- Dumping data for table osszetevok
-- 

/*!40000 ALTER TABLE `osszetevok` DISABLE KEYS */;
INSERT INTO `osszetevok`(`Id`,`Nev`) VALUES(9,'Bacon'),(1,'Buci'),(7,'Hagyma'),(2,'Marhahús pogácsa'),(4,'Paradicsom'),(3,'Sajt'),(5,'Saláta'),(8,'Titkos szósz'),(10,'Tojás'),(6,'Uborka');
/*!40000 ALTER TABLE `osszetevok` ENABLE KEYS */;

-- 
-- Definition of user
-- 

DROP TABLE IF EXISTS `user`;
CREATE TABLE IF NOT EXISTS `user` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `FelhasznaloNev` varchar(100) NOT NULL,
  `TeljesNev` varchar(60) NOT NULL,
  `SALT` varchar(64) NOT NULL,
  `HASH` varchar(64) NOT NULL,
  `Email` varchar(100) NOT NULL,
  `Jogosultsag` int(1) NOT NULL,
  `Aktiv` int(1) NOT NULL,
  `RegisztracioDatuma` datetime DEFAULT current_timestamp(),
  `ProfilKepUtvonal` varchar(64) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `FelhasznaloNev` (`FelhasznaloNev`),
  UNIQUE KEY `Email` (`Email`),
  KEY `Email_2` (`Email`),
  KEY `Jogosultsag` (`Jogosultsag`),
  CONSTRAINT `user_ibfk_1` FOREIGN KEY (`Jogosultsag`) REFERENCES `jogok` (`Szint`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=36 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

-- 
-- Dumping data for table user
-- 

/*!40000 ALTER TABLE `user` DISABLE KEYS */;
INSERT INTO `user`(`Id`,`FelhasznaloNev`,`TeljesNev`,`SALT`,`HASH`,`Email`,`Jogosultsag`,`Aktiv`,`RegisztracioDatuma`,`ProfilKepUtvonal`) VALUES(1,'a','Kerényi Róbert','rGf2z2851khzHOEOfrogigkkAY3K5Epa3ijBFLQ726hdGMlgJTJ2v3c9vZzyttce','455d38c91401fd5ef758ca4d106db37cbe5b03c550943a86ab1494d147d4b03e','kerenyir@kkszki.hu',9,1,'2025-02-09 00:00:00','cat.jpg'),(25,'s','string','cvFn9HApbZ8I5tSujVkIkv7ygzwQEbHh32FBBcA62T7wZqIsWyAUogKnNw7X0HsP','815af60cf53b422fab6f98ad9524df35a2017f17074ae185aa645c320f25ee87','stringdssdsd',9,1,'2025-02-10 13:01:48','lama.jpg'),(26,'pók','Spider Man','LLF5655T0O2rxHyEqPK2CcbuLorHl404Rf09GFlmIZD5uT6kgyeN2LP0fBkPnn5v','feec7d92e30e61c28a640e6406e589f6f4a92edbd01c8873ebb4b44809efcce4','pok@pok.hu',1,1,'2025-02-10 13:02:59','pocok.jpg'),(29,'hj','hj','AGik1NHsuJsbmQlRZ0jhd14JlayJlKas6CNfOBnCv0RAnBiqqOq9MnhRmwjG72ic','8996f9532182c6321d426e3f4a6100f6e74d055e0b9d035f6cd2865e33780c6e','hj',9,1,'2025-02-12 00:00:00','JMKR.jpg'),(30,'ui','uiui','vXCk9FtRb7PZGgOppGaAzkskACplads2oix2yAftK7xRCV8qLQr0SRsjKAHj7QN2','a4de5e6b4c45c349cc3c6c39745e06fcd6a3dcc14c6b62607199aa9a6df74553','uiuiu',9,1,'2025-02-14 00:00:00','default.jpg'),(35,'string','string','string','473287f8298dba7163a897908958f7c0eae733e25d2e027992ea2edc9bed2fa8','barkoz@kkszki.hu',1,1,'2025-11-28 10:43:10','string');
/*!40000 ALTER TABLE `user` ENABLE KEYS */;


/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;
/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;


-- Dump completed on 2025-12-12 11:15:18
-- Total time: 0:0:0:0:355 (d:h:m:s:ms)
