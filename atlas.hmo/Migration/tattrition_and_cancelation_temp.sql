/*
 Navicat Premium Data Transfer

 Source Server         : atlas_dev
 Source Server Type    : MySQL
 Source Server Version : 50148
 Source Host           : 10.195.29.8:3306
 Source Schema         : atlas_hmo

 Target Server Type    : MySQL
 Target Server Version : 50148
 File Encoding         : 65001

 Date: 25/07/2022 19:47:49
*/

SET NAMES utf8;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for tattrition_and_cancelation_temp
-- ----------------------------
DROP TABLE IF EXISTS `tattrition_and_cancelation_temp`;
CREATE TABLE `tattrition_and_cancelation_temp`  (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `UniqueID` varchar(50) CHARACTER SET utf8 COLLATE utf8_unicode_ci NULL DEFAULT NULL,
  `PolicyNo` varchar(50) CHARACTER SET utf8 COLLATE utf8_unicode_ci NULL DEFAULT NULL,
  `EmployeeNo` varchar(50) CHARACTER SET utf8 COLLATE utf8_unicode_ci NULL DEFAULT NULL,
  `TempID` varchar(50) CHARACTER SET utf8 COLLATE utf8_unicode_ci NULL DEFAULT NULL,
  `RowNo` varchar(50) CHARACTER SET utf8 COLLATE utf8_unicode_ci NULL DEFAULT NULL,
  PRIMARY KEY (`ID`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 2 CHARACTER SET = utf8 COLLATE = utf8_unicode_ci ROW_FORMAT = COMPACT;

SET FOREIGN_KEY_CHECKS = 1;
