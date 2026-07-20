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

 Date: 06/06/2022 23:28:33
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for tfinal_pay
-- ----------------------------
DROP TABLE IF EXISTS `tfinal_pay`;
CREATE TABLE `tfinal_pay`  (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `EmployeeNo` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `CancellationDate` datetime NULL DEFAULT NULL,
  `OffboardingDate` datetime NULL DEFAULT NULL,
  `DateReportedDate` datetime NULL DEFAULT NULL,
  `DateReportedToMaxicare` datetime NULL DEFAULT NULL,
  `DateReceivedFromMaxicare` datetime NULL DEFAULT NULL,
  `UEFRemarksEndorsement` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `PromotedToLvl` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `CancellationDateAfterProm` datetime NULL DEFAULT NULL,
  `OffboardingDateAfterProm` datetime NULL DEFAULT NULL,
  `DateReportedAfterProm` datetime NULL DEFAULT NULL,
  `RemarkForOffboarding` varchar(255) CHARACTER SET utf8 COLLATE utf8_czech_ci NULL DEFAULT NULL,
  `CreatedDate` datetime NULL DEFAULT NULL,
  PRIMARY KEY (`ID`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8 COLLATE = utf8_czech_ci ROW_FORMAT = Compact;

SET FOREIGN_KEY_CHECKS = 1;
