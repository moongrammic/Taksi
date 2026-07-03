-- Тестовые данные для БД taksi (если таблицы пустые)

INSERT INTO CarClasses (ClassName) VALUES ('Эконом'), ('Комфорт');

INSERT INTO Tariffs (ClassID, BasePrice, PricePerKm, PricePerMinute) 
VALUES (1, 99.00, 15.00, 5.00), (2, 149.00, 20.00, 8.00);

INSERT INTO Cars (ClassID, Model, LicensePlate, Color, IsFleetCar) 
VALUES (1, 'Hyundai Solaris', 'А123АА70', 'Белый', 1);

INSERT INTO Drivers (FirstName, LastName, Phone, LicenseNumber) 
VALUES ('Иван', 'Петров', '+79991234567', '70ВУ123456');

INSERT INTO DriverShifts (DriverID, CarID) VALUES (1, 1);

INSERT INTO Employees (FirstName, LastName, Position, Login, PasswordHash)
VALUES 
('С. О.', 'Сулаев', 'Администратор', 'admin_so', 'hashed_pass_1'),
('А. С.', 'Кравцов', 'Диспетчер', 'disp_ak', 'hashed_pass_2');

INSERT INTO Passengers (Phone, PassengerName) VALUES ('+79130001122', 'Алексей');

INSERT INTO AdditionalServices (ServiceName, Price) VALUES ('Детское кресло', 100.00), ('Перевозка питомца', 150.00);

INSERT INTO Orders (DispatcherID, DriverID, PassengerID, AddressFrom, AddressTo, OrderStatus, PaymentType, PaymentStatus, TotalAmount)
VALUES (2, 1, 1, 'ул. Вершинина, 39А', 'пр. Ленина, 36', 'Выполнен', 'Перевод', 'Оплачено', 350.00);

INSERT INTO OrderStatusHistory (OrderID, Status) VALUES (1, 'Новый'), (1, 'Назначен'), (1, 'Выполнен');

INSERT INTO OrderServices (OrderID, ServiceID) VALUES (1, 1);
