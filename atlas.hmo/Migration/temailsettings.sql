/*
 Navicat MySQL Data Transfer

 Source Server         : atlas_dev_prod
 Source Server Type    : MySQL
 Source Server Version : 50148
 Source Host           : 10.195.29.8:3306
 Source Schema         : atlas_hmo

 Target Server Type    : MySQL
 Target Server Version : 50148
 File Encoding         : 65001

 Date: 08/06/2022 01:15:57
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for temailsettings
-- ----------------------------
DROP TABLE IF EXISTS `temailsettings`;
CREATE TABLE `temailsettings`  (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `SmtpServer` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `Port` int(11) NULL DEFAULT NULL,
  `IsSSL` tinyint(7) NULL DEFAULT NULL,
  `Host` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `Password` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `Interval` int(11) NULL DEFAULT NULL,
  `Attempt` int(11) NULL DEFAULT NULL,
  `CreatedDate` varchar(255) CHARACTER SET utf8 COLLATE utf8_unicode_ci NULL DEFAULT NULL,
  `IsActive` tinyint(7) NULL DEFAULT NULL,
  `Path` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  PRIMARY KEY (`ID`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 8 CHARACTER SET = utf8 COLLATE = utf8_czech_ci ROW_FORMAT = Compact;

SET FOREIGN_KEY_CHECKS = 1;
