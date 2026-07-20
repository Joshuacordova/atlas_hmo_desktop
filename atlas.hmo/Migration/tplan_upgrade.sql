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

 Date: 06/06/2022 23:28:43
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for tplan_upgrade
-- ----------------------------
DROP TABLE IF EXISTS `tplan_upgrade`;
CREATE TABLE `tplan_upgrade`  (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `EmployeeNo` int(11) NULL DEFAULT NULL,
  `LastName` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `FirstName` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `MiddleName` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `Extension` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `PromToLevel` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `PromDate` datetime NULL DEFAULT NULL,
  `DateEndorseToMaxicare` datetime NULL DEFAULT NULL,
  `DateReceivedFromMaxicare` datetime NULL DEFAULT NULL,
  `UEFRemarksForProm` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `RemarksForProm` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `NewMBLAfterProm` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `DateCreated` datetime NULL DEFAULT NULL,
  PRIMARY KEY (`ID`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8 COLLATE = utf8_czech_ci ROW_FORMAT = Compact;

SET FOREIGN_KEY_CHECKS = 1;
