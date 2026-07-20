
  CREATE  TABLE `atlas_hmo`.`tassignment_category` (
  `id` INT NOT NULL AUTO_INCREMENT ,
  `name` VARCHAR(45) NULL ,
  `timestamp` VARCHAR(45) NULL ,
  PRIMARY KEY (`id`) );

 INSERT INTO `atlas_hmo`.`tassignment_category` (`name`, `timestamp`) 
VALUES 
('Full time - Regular', CURRENT_TIMESTAMP()),
('Part time - Regular', CURRENT_TIMESTAMP()),
('Full time - Business Partner', CURRENT_TIMESTAMP()),
('Part time - Business Partner', CURRENT_TIMESTAMP()),
('Full time - Fixed Term', CURRENT_TIMESTAMP()),
('Full time - Seasonal', CURRENT_TIMESTAMP()),
('Full time - Contractor', CURRENT_TIMESTAMP())
