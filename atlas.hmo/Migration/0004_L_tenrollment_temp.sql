delimiter $$

CREATE TABLE `tenrollment_temp` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `UniqueId` varchar(45) COLLATE utf8_unicode_ci DEFAULT NULL,
  `PolicyNo` varchar(150) COLLATE utf8_unicode_ci DEFAULT NULL,
  `CardNo` varchar(150) COLLATE utf8_unicode_ci DEFAULT NULL,
  `EmployeeNo` varchar(150) COLLATE utf8_unicode_ci DEFAULT NULL,
  `LastName` varchar(150) COLLATE utf8_unicode_ci DEFAULT NULL,
  `FirstName` varchar(150) COLLATE utf8_unicode_ci DEFAULT NULL,
  `Gender` varchar(50) COLLATE utf8_unicode_ci DEFAULT NULL,
  `MemberType` varchar(150) COLLATE utf8_unicode_ci DEFAULT NULL,
  `RegDate` varchar(150) COLLATE utf8_unicode_ci DEFAULT NULL,
  `BirthDate` varchar(150) COLLATE utf8_unicode_ci DEFAULT NULL,
  `TempId` varchar(20) COLLATE utf8_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`ID`) USING BTREE
) ENGINE=InnoDB AUTO_INCREMENT=1116 DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci$$

