
  CREATE  TABLE `atlas_hmo`.`trank` (
  `id` INT NOT NULL AUTO_INCREMENT ,
  `name` VARCHAR(45) NULL ,
  `timestamp` VARCHAR(45) NULL ,
  PRIMARY KEY (`id`) );

 INSERT INTO `atlas_hmo`.`trank` (`name`, `timestamp`) 
VALUES 
('Rank & File', CURRENT_TIMESTAMP()),
('MANAGER', CURRENT_TIMESTAMP()),
('DIRECTOR', CURRENT_TIMESTAMP()),
('Rank & File Day 1', CURRENT_TIMESTAMP())
