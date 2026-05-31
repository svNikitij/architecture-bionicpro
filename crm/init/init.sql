-- Создание таблиц
CREATE TABLE ssos (
    id SERIAL PRIMARY KEY,
    sso_name VARCHAR(100) NOT NULL
);

CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    first_name VARCHAR(50) NOT NULL,
    last_name VARCHAR(50) NOT NULL,
    sub int NOT NULL,
    sub_type int,
    FOREIGN KEY (sub_type) REFERENCES ssos(id) ON DELETE SET NULL
);

CREATE TABLE products (
    id SERIAL PRIMARY KEY,
    product_guid UUID NOT NULL UNIQUE,
    product_name VARCHAR(100) NOT NULL
);

CREATE TABLE user_products (
    user_id INT NOT NULL,
    product_id INT NOT NULL,
    PRIMARY KEY (user_id, product_id),
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
);

INSERT INTO ssos (sso_name) VALUES
('google'),
('facebook'),
('twitter'),
('keycloak');

-- Заполнение тестовыми пользователями
INSERT INTO users (first_name, last_name, sub, sub_type) VALUES
('Николай', 'Петров', 23345, 1),
('Дарья', 'Иванова', 67890, 2),
('Василий', 'Иванов', 12345, 1),
('Екатерина', 'Сидорова', 56789, 4);

-- Заполнение тестовыми продуктами
INSERT INTO products (product_guid, product_name) VALUES
(gen_random_uuid(), 'Тип 1'),
(gen_random_uuid(), 'Тип 2'),
(gen_random_uuid(), 'Тип Экстра');

-- Привязка пользователей к продуктам
INSERT INTO user_products (user_id, product_id) VALUES
(1, 1),
(1, 2),
(2, 3),
(3, 2),
(4, 1);
