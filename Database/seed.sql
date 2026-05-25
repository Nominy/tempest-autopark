-- Tempest Autopark deterministic seed data.
-- Import Database/schema.sql first.

SET NAMES utf8mb4 COLLATE utf8mb4_unicode_ci;

USE `tempest_autopark`;

SET FOREIGN_KEY_CHECKS = 0;
TRUNCATE TABLE `expenses`;
TRUNCATE TABLE `service_records`;
TRUNCATE TABLE `sales`;
TRUNCATE TABLE `customers`;
TRUNCATE TABLE `cars`;
TRUNCATE TABLE `models`;
TRUNCATE TABLE `brands`;
TRUNCATE TABLE `employees`;
TRUNCATE TABLE `dealerships`;
TRUNCATE TABLE `suppliers`;
SET FOREIGN_KEY_CHECKS = 1;

DROP PROCEDURE IF EXISTS seed_tempest_autopark;
DELIMITER $$

CREATE PROCEDURE seed_tempest_autopark()
BEGIN
  DECLARE supplier_index INT DEFAULT 1;
  DECLARE dealership_index INT DEFAULT 1;
  DECLARE employee_index INT DEFAULT 1;
  DECLARE customer_index INT DEFAULT 1;
  DECLARE model_index INT DEFAULT 1;
  DECLARE car_index INT DEFAULT 1;
  DECLARE sale_index INT DEFAULT 1;
  DECLARE service_index INT DEFAULT 1;
  DECLARE expense_index INT DEFAULT 1;

  INSERT INTO `brands` (`name`, `country`) VALUES
    ('Toyota', 'Япония'),
    ('BMW', 'Германия'),
    ('Mercedes-Benz', 'Германия'),
    ('Hyundai', 'Корея'),
    ('Kia', 'Корея'),
    ('Volkswagen', 'Германия'),
    ('Audi', 'Германия'),
    ('Lada', 'Россия'),
    ('Geely', 'Китай'),
    ('Chery', 'Китай');

  WHILE supplier_index <= 20 DO
    INSERT INTO `suppliers` (`name`, `country`, `phone`, `email`, `rating`)
    VALUES (
      CONCAT('Поставщик ', LPAD(supplier_index, 2, '0')),
      CASE MOD(supplier_index, 5)
        WHEN 0 THEN 'Россия'
        WHEN 1 THEN 'Германия'
        WHEN 2 THEN 'Китай'
        WHEN 3 THEN 'Корея'
        ELSE 'Япония'
      END,
      CONCAT('+7 495 ', LPAD(1000000 + supplier_index, 7, '0')),
      CONCAT('supplier', supplier_index, '@tempest-auto.local'),
      ROUND(4.00 + (MOD(supplier_index, 10) / 10), 2)
    );
    SET supplier_index = supplier_index + 1;
  END WHILE;

  WHILE dealership_index <= 5 DO
    INSERT INTO `dealerships` (`name`, `city`, `address`, `manager`)
    VALUES (
      CONCAT('Tempest Auto ', dealership_index),
      CASE dealership_index
        WHEN 1 THEN 'Москва'
        WHEN 2 THEN 'Санкт-Петербург'
        WHEN 3 THEN 'Казань'
        WHEN 4 THEN 'Екатеринбург'
        ELSE 'Новосибирск'
      END,
      CONCAT('проспект Автопарка, ', dealership_index * 10),
      CONCAT('Руководитель ', dealership_index)
    );
    SET dealership_index = dealership_index + 1;
  END WHILE;

  WHILE employee_index <= 50 DO
    INSERT INTO `employees` (`dealership_id`, `full_name`, `position`, `salary`, `hire_date`)
    VALUES (
      1 + MOD(employee_index - 1, 5),
      CONCAT('Сотрудник ', LPAD(employee_index, 2, '0')),
      CASE MOD(employee_index, 5)
        WHEN 0 THEN 'Директор салона'
        WHEN 1 THEN 'Менеджер продаж'
        WHEN 2 THEN 'Специалист сервиса'
        WHEN 3 THEN 'Бухгалтер'
        ELSE 'Логист'
      END,
      55000 + MOD(employee_index * 7300, 125000),
      DATE_ADD('2018-01-01', INTERVAL employee_index * 31 DAY)
    );
    SET employee_index = employee_index + 1;
  END WHILE;

  WHILE customer_index <= 150 DO
    INSERT INTO `customers` (`full_name`, `phone`, `email`, `city`)
    VALUES (
      CONCAT('Клиент ', LPAD(customer_index, 3, '0')),
      CONCAT('+7 900 ', LPAD(2000000 + customer_index, 7, '0')),
      CONCAT('client', customer_index, '@mail.local'),
      CASE MOD(customer_index, 6)
        WHEN 0 THEN 'Москва'
        WHEN 1 THEN 'Санкт-Петербург'
        WHEN 2 THEN 'Казань'
        WHEN 3 THEN 'Екатеринбург'
        WHEN 4 THEN 'Новосибирск'
        ELSE 'Самара'
      END
    );
    SET customer_index = customer_index + 1;
  END WHILE;

  WHILE model_index <= 40 DO
    INSERT INTO `models` (`brand_id`, `name`, `body_type`, `fuel_type`, `transmission`)
    VALUES (
      1 + MOD(model_index - 1, 10),
      CONCAT('Model ', LPAD(model_index, 2, '0')),
      CASE MOD(model_index, 5)
        WHEN 0 THEN 'Седан'
        WHEN 1 THEN 'Кроссовер'
        WHEN 2 THEN 'Хэтчбек'
        WHEN 3 THEN 'Универсал'
        ELSE 'Лифтбек'
      END,
      CASE MOD(model_index, 4)
        WHEN 0 THEN 'Бензин'
        WHEN 1 THEN 'Дизель'
        WHEN 2 THEN 'Гибрид'
        ELSE 'Электро'
      END,
      CASE MOD(model_index, 3)
        WHEN 0 THEN 'Автомат'
        WHEN 1 THEN 'Робот'
        ELSE 'Механика'
      END
    );
    SET model_index = model_index + 1;
  END WHILE;

  WHILE car_index <= 1000 DO
    INSERT INTO `cars` (
      `vin`, `model_id`, `year`, `color`, `mileage`, `engine_volume`, `horsepower`,
      `price`, `purchase_price`, `status`, `supplier_id`, `dealership_id`
    )
    VALUES (
      CONCAT('TMP', LPAD(car_index, 14, '0')),
      1 + MOD(car_index - 1, 40),
      2014 + MOD(car_index, 12),
      CASE MOD(car_index, 8)
        WHEN 0 THEN 'Белый'
        WHEN 1 THEN 'Черный'
        WHEN 2 THEN 'Серебристый'
        WHEN 3 THEN 'Синий'
        WHEN 4 THEN 'Красный'
        WHEN 5 THEN 'Серый'
        WHEN 6 THEN 'Зеленый'
        ELSE 'Коричневый'
      END,
      MOD(car_index * 137, 180000),
      ROUND(1.4 + (MOD(car_index, 25) / 10), 1),
      90 + MOD(car_index * 7, 330),
      850000 + MOD(car_index * 93000, 5200000),
      700000 + MOD(car_index * 87000, 4300000),
      CASE WHEN MOD(car_index, 12) = 0 THEN 'Резерв' ELSE 'В наличии' END,
      1 + MOD(car_index - 1, 20),
      1 + MOD(car_index - 1, 5)
    );
    SET car_index = car_index + 1;
  END WHILE;

  WHILE sale_index <= 260 DO
    INSERT INTO `sales` (`car_id`, `customer_id`, `employee_id`, `sale_date`, `sale_price`, `payment_method`)
    VALUES (
      sale_index,
      1 + MOD(sale_index - 1, 150),
      1 + MOD(sale_index - 1, 50),
      DATE_ADD('2024-01-01', INTERVAL sale_index DAY),
      (SELECT ROUND(`price` * 0.97 + MOD(sale_index * 1250, 65000), 2) FROM `cars` WHERE `id` = sale_index),
      CASE MOD(sale_index, 4)
        WHEN 0 THEN 'Наличные'
        WHEN 1 THEN 'Карта'
        WHEN 2 THEN 'Кредит'
        ELSE 'Лизинг'
      END
    );
    UPDATE `cars` SET `status` = 'Продан' WHERE `id` = sale_index;
    SET sale_index = sale_index + 1;
  END WHILE;

  WHILE service_index <= 320 DO
    INSERT INTO `service_records` (`car_id`, `service_date`, `description`, `cost`, `provider`)
    VALUES (
      1 + MOD(service_index - 1, 1000),
      DATE_ADD('2024-03-01', INTERVAL service_index DAY),
      CASE MOD(service_index, 5)
        WHEN 0 THEN 'Плановое ТО'
        WHEN 1 THEN 'Замена масла'
        WHEN 2 THEN 'Диагностика'
        WHEN 3 THEN 'Кузовной ремонт'
        ELSE 'Подготовка к продаже'
      END,
      6000 + MOD(service_index * 1750, 85000),
      CONCAT('Сервисный центр ', 1 + MOD(service_index - 1, 8))
    );
    SET service_index = service_index + 1;
  END WHILE;

  WHILE expense_index <= 120 DO
    INSERT INTO `expenses` (`dealership_id`, `expense_date`, `category`, `amount`, `comment`)
    VALUES (
      1 + MOD(expense_index - 1, 5),
      DATE_ADD('2024-01-15', INTERVAL expense_index * 3 DAY),
      CASE MOD(expense_index, 4)
        WHEN 0 THEN 'Зарплаты'
        WHEN 1 THEN 'Логистика'
        WHEN 2 THEN 'Реклама'
        ELSE 'Обслуживание салона'
      END,
      25000 + MOD(expense_index * 9100, 420000),
      CONCAT('Плановая статья расходов ', expense_index)
    );
    SET expense_index = expense_index + 1;
  END WHILE;
END$$

DELIMITER ;

CALL seed_tempest_autopark();
DROP PROCEDURE IF EXISTS seed_tempest_autopark;
