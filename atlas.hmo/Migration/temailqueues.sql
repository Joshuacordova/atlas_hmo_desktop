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

 Date: 08/06/2022 01:15:44
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for temailqueues
-- ----------------------------
DROP TABLE IF EXISTS `temailqueues`;
CREATE TABLE `temailqueues`  (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `Sender` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NOT NULL,
  `Receiver` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NOT NULL,
  `Title` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NOT NULL,
  `Body` text CHARACTER SET utf8 COLLATE utf8_czech_ci NOT NULL,
  `IsSend` bit(1) NULL DEFAULT NULL,
  `Attempt` int(11) NULL DEFAULT NULL,
  `FileName` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `DateSend` datetime NULL DEFAULT NULL,
  `CreatedDate` datetime NULL DEFAULT NULL,
  PRIMARY KEY (`ID`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 2 CHARACTER SET = utf8 COLLATE = utf8_czech_ci ROW_FORMAT = Compact;

SET FOREIGN_KEY_CHECKS = 1;
