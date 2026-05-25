-- Tempest Autopark database schema
-- Import this file first, then import seed.sql.

SET NAMES utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE DATABASE IF NOT EXISTS `tempest_autopark`
  DEFAULT CHARACTER SET utf8mb4
  DEFAULT COLLATE utf8mb4_unicode_ci;

USE `tempest_autopark`;

SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS `expenses`;
DROP TABLE IF EXISTS `service_records`;
DROP TABLE IF EXISTS `sales`;
DROP TABLE IF EXISTS `customers`;
DROP TABLE IF EXISTS `cars`;
DROP TABLE IF EXISTS `models`;
DROP TABLE IF EXISTS `brands`;
DROP TABLE IF EXISTS `employees`;
DROP TABLE IF EXISTS `dealerships`;
DROP TABLE IF EXISTS `suppliers`;
SET FOREIGN_KEY_CHECKS = 1;

CREATE TABLE IF NOT EXISTS `suppliers` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `name` VARCHAR(120) NOT NULL,
  `country` VARCHAR(80) NOT NULL,
  `phone` VARCHAR(40) NOT NULL,
  `email` VARCHAR(120) NOT NULL,
  `rating` DECIMAL(3,2) NOT NULL DEFAULT 4.50,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_suppliers_email` (`email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `dealerships` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `name` VARCHAR(120) NOT NULL,
  `city` VARCHAR(80) NOT NULL,
  `address` VARCHAR(180) NOT NULL,
  `manager` VARCHAR(120) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `employees` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `dealership_id` INT NOT NULL,
  `full_name` VARCHAR(140) NOT NULL,
  `position` VARCHAR(80) NOT NULL,
  `salary` DECIMAL(12,2) NOT NULL,
  `hire_date` DATE NOT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_employees_dealership` (`dealership_id`),
  CONSTRAINT `fk_employees_dealerships`
    FOREIGN KEY (`dealership_id`) REFERENCES `dealerships` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `brands` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `name` VARCHAR(80) NOT NULL,
  `country` VARCHAR(80) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_brands_name` (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `models` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `brand_id` INT NOT NULL,
  `name` VARCHAR(100) NOT NULL,
  `body_type` VARCHAR(60) NOT NULL,
  `fuel_type` VARCHAR(60) NOT NULL,
  `transmission` VARCHAR(60) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_models_brand` (`brand_id`),
  CONSTRAINT `fk_models_brands`
    FOREIGN KEY (`brand_id`) REFERENCES `brands` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `cars` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `vin` VARCHAR(17) NOT NULL,
  `model_id` INT NOT NULL,
  `year` INT NOT NULL,
  `color` VARCHAR(60) NOT NULL,
  `mileage` INT NOT NULL,
  `engine_volume` DECIMAL(3,1) NOT NULL,
  `horsepower` INT NOT NULL,
  `price` DECIMAL(12,2) NOT NULL,
  `purchase_price` DECIMAL(12,2) NOT NULL,
  `status` VARCHAR(40) NOT NULL DEFAULT 'В наличии',
  `supplier_id` INT NOT NULL,
  `dealership_id` INT NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_cars_vin` (`vin`),
  KEY `idx_cars_model` (`model_id`),
  KEY `idx_cars_supplier` (`supplier_id`),
  KEY `idx_cars_dealership` (`dealership_id`),
  KEY `idx_cars_status` (`status`),
  CONSTRAINT `fk_cars_models`
    FOREIGN KEY (`model_id`) REFERENCES `models` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_cars_suppliers`
    FOREIGN KEY (`supplier_id`) REFERENCES `suppliers` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_cars_dealerships`
    FOREIGN KEY (`dealership_id`) REFERENCES `dealerships` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `customers` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `full_name` VARCHAR(140) NOT NULL,
  `phone` VARCHAR(40) NOT NULL,
  `email` VARCHAR(120) NOT NULL,
  `city` VARCHAR(80) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_customers_email` (`email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `sales` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `car_id` INT NOT NULL,
  `customer_id` INT NOT NULL,
  `employee_id` INT NOT NULL,
  `sale_date` DATE NOT NULL,
  `sale_price` DECIMAL(12,2) NOT NULL,
  `payment_method` VARCHAR(60) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_sales_car` (`car_id`),
  KEY `idx_sales_customer` (`customer_id`),
  KEY `idx_sales_employee` (`employee_id`),
  KEY `idx_sales_date` (`sale_date`),
  CONSTRAINT `fk_sales_cars`
    FOREIGN KEY (`car_id`) REFERENCES `cars` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_sales_customers`
    FOREIGN KEY (`customer_id`) REFERENCES `customers` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_sales_employees`
    FOREIGN KEY (`employee_id`) REFERENCES `employees` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `service_records` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `car_id` INT NOT NULL,
  `service_date` DATE NOT NULL,
  `description` VARCHAR(220) NOT NULL,
  `cost` DECIMAL(12,2) NOT NULL,
  `provider` VARCHAR(120) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_service_car` (`car_id`),
  KEY `idx_service_date` (`service_date`),
  CONSTRAINT `fk_service_cars`
    FOREIGN KEY (`car_id`) REFERENCES `cars` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `expenses` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `dealership_id` INT NOT NULL,
  `expense_date` DATE NOT NULL,
  `category` VARCHAR(80) NOT NULL,
  `amount` DECIMAL(12,2) NOT NULL,
  `comment` VARCHAR(220) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_expenses_dealership` (`dealership_id`),
  KEY `idx_expenses_date` (`expense_date`),
  CONSTRAINT `fk_expenses_dealerships`
    FOREIGN KEY (`dealership_id`) REFERENCES `dealerships` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
