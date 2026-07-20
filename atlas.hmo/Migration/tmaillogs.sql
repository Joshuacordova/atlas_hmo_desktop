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

 Date: 08/06/2022 01:16:16
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for tmaillogs
-- ----------------------------
DROP TABLE IF EXISTS `tmaillogs`;
CREATE TABLE `tmaillogs`  (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `Error` longtext CHARACTER SET utf8 COLLATE utf8_unicode_ci NULL,
  `DateCreated` varchar(255) CHARACTER SET utf8 COLLATE utf8_unicode_ci NULL DEFAULT NULL,
  PRIMARY KEY (`ID`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 27 CHARACTER SET = utf8 COLLATE = utf8_unicode_ci ROW_FORMAT = Compact;

SET FOREIGN_KEY_CHECKS = 1;
