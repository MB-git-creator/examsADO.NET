INSERT INTO products (name, description, price, category, stock_quantity, manufacturer) VALUES
('Product 1', 'Description for product 1', 19.99, 'Category A', 100, 'Manufacturer X'),
('Product 2', 'Description for product 2', 29.99, 'Category B', 150, 'Manufacturer Y'),
('Product 3', 'Description for product 3', 39.99, 'Category A', 200, 'Manufacturer Z'),
('Product 4', 'Description for product 4', 24.99, 'Category C', 120, 'Manufacturer X'),
('Product 5', 'Description for product 5', 49.99, 'Category B', 80, 'Manufacturer Y'),
('Product 6', 'Description for product 6', 59.99, 'Category C', 60, 'Manufacturer Z'),
('Product 7', 'Description for product 7', 15.99, 'Category A', 250, 'Manufacturer X'),
('Product 8', 'Description for product 8', 34.99, 'Category B', 90, 'Manufacturer Y'),
('Product 9', 'Description for product 9', 44.99, 'Category C', 110, 'Manufacturer Z'),
('Product 10', 'Description for product 10', 27.99, 'Category A', 130, 'Manufacturer X');

INSERT INTO customers (first_name, last_name, email, phone, address, registration_date) VALUES
('Ivan', 'Ivanov', 'ivanov@example.com', '+71234567890', 'Address 1', '2024-01-10'),
('Maria', 'Petrova', 'petrova@example.com', '+71234567891', 'Address 2', '2024-02-05'),
('Alexey', 'Sidorov', 'sidorov@example.com', '+71234567892', 'Address 3', '2024-03-12'),
('Elena', 'Smirnova', 'smirnova@example.com', '+71234567893', 'Address 4', '2024-04-18'),
('Sergey', 'Kuznetsov', 'kuznetsov@example.com', '+71234567894', 'Address 5', '2024-05-22'),
('Natalia', 'Volkova', 'volkova@example.com', '+71234567895', 'Address 6', '2024-06-30'),
('Dmitry', 'Orlov', 'orlov@example.com', '+71234567896', 'Address 7', '2024-07-15'),
('Olga', 'Morozova', 'morozova@example.com', '+71234567897', 'Address 8', '2024-08-20'),
('Pavel', 'Fedorov', 'fedorov@example.com', '+71234567898', 'Address 9', '2024-09-05'),
('Svetlana', 'Nikitina', 'nikitina@example.com', '+71234567899', 'Address 10', '2024-10-11');

INSERT INTO orders (customer_id, product_id, order_date, quantity, total_price, status) VALUES
(1, 2, '2024-02-15 10:00:00', 2, 59.98, 'новый'),
(2, 5, '2024-03-16 11:30:00', 1, 49.99, 'обработан'),
(3, 1, '2024-04-20 09:45:00', 3, 59.97, 'новый'),
(4, 7, '2024-05-05 14:20:00', 2, 31.98, 'отменён'),
(5, 4, '2024-06-10 16:00:00', 1, 24.99, 'обработан'),
(6, 9, '2024-07-12 12:15:00', 2, 89.98, 'новый'),
(7, 3, '2024-08-18 13:50:00', 1, 39.99, 'обработан'),
(8, 8, '2024-09-22 15:05:00', 4, 139.96, 'новый'),
(9, 10, '2024-10-30 10:30:00', 2, 55.98, 'обработан'),
(10, 6, '2024-11-11 17:40:00', 1, 59.99, 'новый');
