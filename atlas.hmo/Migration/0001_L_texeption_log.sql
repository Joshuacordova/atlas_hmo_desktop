CREATE  TABLE `atlas_hmo`.`texception_logs` (
  `id` INT NOT NULL AUTO_INCREMENT ,
  `userid` VARCHAR(45) NULL ,
  `username` VARCHAR(100) NULL ,
  `useremail` VARCHAR(45) NULL ,
  `message` MEDIUMTEXT NULL ,
  `innermessage` MEDIUMTEXT NULL ,
  `stacktrace` LONGTEXT NULL ,
  `timestamp` VARCHAR(45) NULL ,
  PRIMARY KEY (`id`) );

