-- =====================================================
-- VeloDriveDB: база данных ООО «ВелосипедДрайв»
-- Создание БД, таблиц и загрузка данных (db/schema.sql)
-- =====================================================
USE master;
GO

IF DB_ID(N'VeloDriveDB') IS NOT NULL
BEGIN
    ALTER DATABASE VeloDriveDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE VeloDriveDB;
END
GO

CREATE DATABASE VeloDriveDB;
GO

USE VeloDriveDB;
GO

-- ---------- Справочники ----------

CREATE TABLE UserRoles (
    RoleId   INT IDENTITY(1,1) NOT NULL,
    RoleName NVARCHAR(50)      NOT NULL,
    CONSTRAINT PK_UserRoles PRIMARY KEY (RoleId),
    CONSTRAINT UQ_UserRoles_RoleName UNIQUE (RoleName)
);

CREATE TABLE Categories (
    CategoryId   INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (CategoryId),
    CONSTRAINT UQ_Categories_CategoryName UNIQUE (CategoryName)
);

CREATE TABLE Manufacturers (
    ManufacturerId   INT IDENTITY(1,1) NOT NULL,
    ManufacturerName NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Manufacturers PRIMARY KEY (ManufacturerId),
    CONSTRAINT UQ_Manufacturers_ManufacturerName UNIQUE (ManufacturerName)
);

CREATE TABLE Suppliers (
    SupplierId   INT IDENTITY(1,1) NOT NULL,
    SupplierName NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Suppliers PRIMARY KEY (SupplierId),
    CONSTRAINT UQ_Suppliers_SupplierName UNIQUE (SupplierName)
);

CREATE TABLE Units (
    UnitId   INT IDENTITY(1,1) NOT NULL,
    UnitName NVARCHAR(20)      NOT NULL,
    CONSTRAINT PK_Units PRIMARY KEY (UnitId),
    CONSTRAINT UQ_Units_UnitName UNIQUE (UnitName)
);

CREATE TABLE OrderStatuses (
    OrderStatusId   INT IDENTITY(1,1) NOT NULL,
    OrderStatusName NVARCHAR(50)      NOT NULL,
    CONSTRAINT PK_OrderStatuses PRIMARY KEY (OrderStatusId),
    CONSTRAINT UQ_OrderStatuses_OrderStatusName UNIQUE (OrderStatusName)
);

CREATE TABLE PickupPoints (
    PickupPointId INT IDENTITY(1,1) NOT NULL,
    Address       NVARCHAR(250)     NOT NULL,
    CONSTRAINT PK_PickupPoints PRIMARY KEY (PickupPointId),
    CONSTRAINT UQ_PickupPoints_Address UNIQUE (Address)
);

-- ---------- Пользователи ----------

CREATE TABLE Users (
    UserId       INT IDENTITY(1,1) NOT NULL,
    RoleId       INT               NOT NULL,
    FullName     NVARCHAR(150)     NOT NULL,
    UserLogin    NVARCHAR(100)     NOT NULL,
    UserPassword NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_UserLogin UNIQUE (UserLogin),
    CONSTRAINT FK_Users_UserRoles FOREIGN KEY (RoleId)
        REFERENCES UserRoles (RoleId)
);

-- ---------- Товары ----------

CREATE TABLE Products (
    ProductId       INT IDENTITY(1,1) NOT NULL,
    Article         NVARCHAR(20)      NOT NULL,
    ProductName     NVARCHAR(200)     NOT NULL,
    UnitId          INT               NOT NULL,
    Price           DECIMAL(10,2)     NOT NULL,
    SupplierId      INT               NOT NULL,
    ManufacturerId  INT               NOT NULL,
    CategoryId      INT               NOT NULL,
    DiscountPercent DECIMAL(5,2)      NOT NULL CONSTRAINT DF_Products_Discount DEFAULT 0,
    StockQuantity   INT               NOT NULL CONSTRAINT DF_Products_Stock DEFAULT 0,
    Description     NVARCHAR(1000)    NULL,
    PhotoPath       NVARCHAR(260)     NULL,  -- путь к фото, NULL = показывать picture.png
    CONSTRAINT PK_Products PRIMARY KEY (ProductId),
    CONSTRAINT UQ_Products_Article UNIQUE (Article),
    CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    CONSTRAINT CK_Products_Discount CHECK (DiscountPercent BETWEEN 0 AND 100),
    CONSTRAINT CK_Products_Stock CHECK (StockQuantity >= 0),
    CONSTRAINT FK_Products_Units FOREIGN KEY (UnitId)
        REFERENCES Units (UnitId),
    CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierId)
        REFERENCES Suppliers (SupplierId),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerId)
        REFERENCES Manufacturers (ManufacturerId),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId)
        REFERENCES Categories (CategoryId)
);

-- ---------- Заказы ----------

CREATE TABLE Orders (
    OrderId       INT IDENTITY(1,1) NOT NULL,
    OrderDate     DATE              NOT NULL,
    DeliveryDate  DATE              NULL,
    PickupPointId INT               NOT NULL,
    UserId        INT               NOT NULL,   -- клиент, оформивший заказ
    ReceiveCode   INT               NOT NULL,
    OrderStatusId INT               NOT NULL,
    CONSTRAINT PK_Orders PRIMARY KEY (OrderId),
    CONSTRAINT CK_Orders_Dates CHECK (DeliveryDate IS NULL OR DeliveryDate >= OrderDate),
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY (PickupPointId)
        REFERENCES PickupPoints (PickupPointId),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId)
        REFERENCES Users (UserId),
    CONSTRAINT FK_Orders_OrderStatuses FOREIGN KEY (OrderStatusId)
        REFERENCES OrderStatuses (OrderStatusId)
);

-- Состав заказа (связь «многие ко многим» заказов и товаров)
CREATE TABLE OrderItems (
    OrderId   INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity  INT NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY (OrderId, ProductId),
    CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    -- удаление заказа удаляет его состав
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId)
        REFERENCES Orders (OrderId) ON DELETE CASCADE,
    -- товар, который есть в заказе, удалить нельзя (NO ACTION)
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId)
        REFERENCES Products (ProductId)
);
GO

-- =====================================================
-- Загрузка данных
-- =====================================================

-- Справочники
INSERT INTO UserRoles (RoleName) VALUES
    (N'Авторизированный клиент'),
    (N'Администратор'),
    (N'Менеджер');

INSERT INTO OrderStatuses (OrderStatusName) VALUES
    (N'Новый'),
    (N'Завершен');

INSERT INTO Units (UnitName) VALUES
    (N'шт.');

INSERT INTO Categories (CategoryName) VALUES
    (N'Велосипед взрослый горный'),
    (N'Велосипед городской взрослый'),
    (N'Велосипед городской подростковый'),
    (N'Велосипед детский горный'),
    (N'Велосипед детский городской');

INSERT INTO Suppliers (SupplierName) VALUES
    (N'kari'),
    (N'ВелоСтрана'),
    (N'ПерспективаГрупп'),
    (N'Скилс'),
    (N'ЯндексМаркет');

INSERT INTO Manufacturers (ManufacturerName) VALUES
    (N'Aero'),
    (N'Fizard'),
    (N'NEXT'),
    (N'Shimano'),
    (N'Skill bike'),
    (N'Slash'),
    (N'kari');

-- Пункты выдачи (Id по порядку строк файла: 1..36)
INSERT INTO PickupPoints (Address) VALUES
    (N'420151, г. Лесной, ул. Вишневая, 32'),
    (N'125061, г. Лесной, ул. Подгорная, 8'),
    (N'630370, г. Лесной, ул. Шоссейная, 24'),
    (N'400562, г. Лесной, ул. Зеленая, 32'),
    (N'614510, г. Лесной, ул. Маяковского, 47'),
    (N'410542, г. Лесной, ул. Светлая, 46'),
    (N'620839, г. Лесной, ул. Цветочная, 8'),
    (N'443890, г. Лесной, ул. Коммунистическая, 1'),
    (N'603379, г. Лесной, ул. Спортивная, 46'),
    (N'603721, г. Лесной, ул. Гоголя, 41'),
    (N'410172, г. Лесной, ул. Северная, 13'),
    (N'614611, г. Лесной, ул. Молодежная, 50'),
    (N'454311, г.Лесной, ул. Новая, 19'),
    (N'660007, г.Лесной, ул. Октябрьская, 19'),
    (N'603036, г. Лесной, ул. Садовая, 4'),
    (N'394060, г.Лесной, ул. Фрунзе, 43'),
    (N'410661, г. Лесной, ул. Школьная, 50'),
    (N'625590, г. Лесной, ул. Коммунистическая, 20'),
    (N'625683, г. Лесной, ул. 8 Марта'),
    (N'450983, г.Лесной, ул. Комсомольская, 26'),
    (N'394782, г. Лесной, ул. Чехова, 3'),
    (N'603002, г. Лесной, ул. Дзержинского, 28'),
    (N'450558, г. Лесной, ул. Набережная, 30'),
    (N'344288, г. Лесной, ул. Чехова, 1'),
    (N'614164, г.Лесной,  ул. Степная, 30'),
    (N'394242, г. Лесной, ул. Коммунистическая, 43'),
    (N'660540, г. Лесной, ул. Солнечная, 25'),
    (N'125837, г. Лесной, ул. Шоссейная, 40'),
    (N'125703, г. Лесной, ул. Партизанская, 49'),
    (N'625283, г. Лесной, ул. Победы, 46'),
    (N'614753, г. Лесной, ул. Полевая, 35'),
    (N'426030, г. Лесной, ул. Маяковского, 44'),
    (N'450375, г. Лесной ул. Клубная, 44'),
    (N'625560, г. Лесной, ул. Некрасова, 12'),
    (N'630201, г. Лесной, ул. Комсомольская, 17'),
    (N'190949, г. Лесной, ул. Мичурина, 26');

-- Пользователи
INSERT INTO Users (RoleId, FullName, UserLogin, UserPassword)
SELECT r.RoleId, v.FullName, v.UserLogin, v.UserPassword
FROM (VALUES
    (N'Администратор', N'Никифорова Весения Николаевна', N'94d5ous@gmail.com', N'uzWC67'),
    (N'Администратор', N'Сазонов Руслан Германович', N'uth4iz@mail.com', N'2L6KZG'),
    (N'Администратор', N'Одинцов Серафим Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9'),
    (N'Менеджер', N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos'),
    (N'Менеджер', N'Ворсин Петр Евгеньевич', N'1qz4kw@mail.com', N'gynQMT'),
    (N'Менеджер', N'Старикова Елена Павловна', N'4np6se@mail.com', N'AtnDjr'),
    (N'Авторизированный клиент', N'Никифорова Анна Семеновна', N'yzls62@outlook.com', N'JlFRCZ'),
    (N'Авторизированный клиент', N'Стелина Евгения Петровна', N'1diph5e@tutanota.com', N'8ntwUp'),
    (N'Авторизированный клиент', N'Михайлюк Анна Вячеславовна', N'tjde7c@yahoo.com', N'YOyhfR'),
    (N'Авторизированный клиент', N'Степанов Михаил Артёмович', N'wpmrc3do@tutanota.com', N'RSbvHv')
) AS v (RoleName, FullName, UserLogin, UserPassword)
JOIN UserRoles r ON r.RoleName = v.RoleName;

-- Товары (фото J532V5 в исходнике пустое, назначено 10.jpg)
INSERT INTO Products (Article, ProductName, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, StockQuantity, Description, PhotoPath)
SELECT v.Article, v.ProductName, u.UnitId, v.Price, s.SupplierId, m.ManufacturerId, c.CategoryId, v.Discount, v.Stock, v.Description, v.PhotoPath
FROM (VALUES
    (N'А112Т4', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 17" Черный (162-172 см)', N'шт.', 19775, N'ВелоСтрана', N'Slash', N'Велосипед взрослый горный', 30, 15, N'Горный велосипед Slash Stream 27.5 (2025) – легкий и надежный компаньон для поездок по пересеченной местности. Мощные шатуны интенсивно передают усилия мышц на вал каретки.', N'Images/1.jpg'),
    (N'G843H5', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 19" Синий (172-182 см)', N'шт.', 19791, N'ВелоСтрана', N'Slash', N'Велосипед взрослый горный', 30, 9, N'В комплектацию включены дисковые механические тормоза RPT DSC-310. Особый упор разработчики рамы данной модели сделали на увеличение прочности мест наибольшей нагрузки.', N'Images/2.jpg'),
    (N'D325D4', N'Велосипед городской подростковый серый', N'шт.', 9919, N'ЯндексМаркет', N'Shimano', N'Велосипед городской подростковый', 5, 12, N'Городской подростковый велосипед - идеальный выбор для активного образа жизни!
Откройте для себя комфорт и свободу передвижения с нашим стильным городским велосипедом.', N'Images/3.jpg'),
    (N'S432T5', N'Велосипед Skill Bike 3051, городской, 21 скорость, сталь, 29" колеса, черно-красный', N'шт.', 16442, N'Скилс', N'Skill bike', N'Велосипед городской взрослый', 15, 15, N'SKILL BIKE модель 3051 - горный велосипед на спицах, обеспечивающий уверенную и комфортную езду как по городским улицам, так и по горной местности.', N'Images/4.jpg'),
    (N'F325D4', N'Велосипед Skillbike 3052, горный, складной, рама 17 дюймов, колеса 26 дюймов, 21 скорость', N'шт.', 17985, N'Скилс', N'Skill bike', N'Велосипед взрослый горный', 18, 50, N'SKILL BIKE модель 3052 - велосипед складной, предназначен для тех, кто ценит комфорт, стиль и максимальную мобильность. Горный велосипед легко помещается в багажник и идеально подходит для активных поездок в городской суете.', N'Images/5.jpg'),
    (N'G432G6', N'Велосипед Skill Bike 3053, горный, двухподвесный, рама 17 дюймов, колеса 26 дюймов, 21 скорость', N'шт.', 17621, N'Скилс', N'Skill bike', N'Велосипед взрослый горный', 20, 0, N'SKILL BIKE модель 3053 - горный велосипед на литых дисках, имеет амортизаторы как на переднем, так и на заднем колесе.', N'Images/6.jpg'),
    (N'H542F5', N'Велосипед MILANO M300, горный, для взрослых, 26", 7 скоростей', N'шт.', 13509, N'ПерспективаГрупп', N'NEXT', N'Велосипед взрослый горный', 4, 5, N'Горный велосипед MILANO M300 с диаметром колес 26 дюйма подойдет для подростков и взрослых, без усилий позволит преодолевать любые непроходимые каменистые поверхности и зоны бездорожья.', N'Images/7.jpg'),
    (N'C346F5', N'Горный велосипед скоростной, колёса 24", рама - 14", черно-красный', N'шт.', 15212, N'ПерспективаГрупп', N'Aero', N'Велосипед детский горный', 5, 4, N'Горный велосипед – это надежный и стильный выбор для любителей активного отдыха. Удобное седло из искусственной кожи и наличие подножки добавляют удобства во время поездок.', N'Images/8.jpg'),
    (N'F256G6', N'26" Велосипед Fizard, 15" алюминий, дисковые тормоза, 21 скорость, серый', N'шт.', 15126, N'ПерспективаГрупп', N'Fizard', N'Велосипед детский горный', 25, 3, N'Горный велосипед Fizard — надёжный универсальный маунтинбайк для города и бездорожья.', N'Images/9.jpg'),
    (N'J532V5', N'Велосипед двухколесный детский 14 дюймов, со светящимися колесами, черный', N'шт.', 6417, N'kari', N'kari', N'Велосипед детский городской', 8, 6, N'Велосипед двухколесный детский 14 дюймов от Kari - это надежный и безопасный транспорт для вашего ребенка.', N'Images/10.jpg')
) AS v (Article, ProductName, UnitName, Price, SupplierName, ManufacturerName, CategoryName, Discount, Stock, Description, PhotoPath)
JOIN Units u ON u.UnitName = v.UnitName
JOIN Suppliers s ON s.SupplierName = v.SupplierName
JOIN Manufacturers m ON m.ManufacturerName = v.ManufacturerName
JOIN Categories c ON c.CategoryName = v.CategoryName;

-- Заказы (OrderId сохраняем из файла; 30.02.2023 исправлено на 28.02.2023)
SET IDENTITY_INSERT Orders ON;
INSERT INTO Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId)
SELECT v.OrderId, v.OrderDate, v.DeliveryDate, v.PickupPointId, u.UserId, v.ReceiveCode, s.OrderStatusId
FROM (VALUES
    (1, '2023-02-27', '2023-04-20', 1, N'Степанов Михаил Артёмович', 901, N'Новый'),
    (2, '2022-09-28', '2023-04-21', 11, N'Никифорова Весения Николаевна', 902, N'Новый'),
    (3, '2023-03-21', '2023-04-22', 2, N'Сазонов Руслан Германович', 903, N'Новый'),
    (4, '2023-02-20', '2023-04-23', 11, N'Одинцов Серафим Артёмович', 904, N'Завершен'),
    (5, '2023-03-17', '2023-04-24', 2, N'Степанов Михаил Артёмович', 905, N'Завершен'),
    (6, '2023-03-01', '2023-04-25', 15, N'Никифорова Весения Николаевна', 906, N'Завершен'),
    (7, '2023-02-28', '2023-04-26', 3, N'Сазонов Руслан Германович', 907, N'Завершен'),
    (8, '2023-03-31', '2023-04-27', 19, N'Одинцов Серафим Артёмович', 908, N'Новый'),
    (9, '2023-04-02', '2023-04-28', 5, N'Степанов Михаил Артёмович', 909, N'Новый'),
    (10, '2023-04-03', '2023-04-29', 19, N'Степанов Михаил Артёмович', 910, N'Новый')
) AS v (OrderId, OrderDate, DeliveryDate, PickupPointId, FullName, ReceiveCode, StatusName)
JOIN Users u ON u.FullName = v.FullName
JOIN OrderStatuses s ON s.OrderStatusName = v.StatusName;
SET IDENTITY_INSERT Orders OFF;

-- Состав заказов
INSERT INTO OrderItems (OrderId, ProductId, Quantity)
SELECT v.OrderId, p.ProductId, v.Quantity
FROM (VALUES
    (1, N'А112Т4', 2),
    (1, N'G843H5', 2),
    (2, N'G843H5', 1),
    (2, N'А112Т4', 1),
    (3, N'D325D4', 10),
    (3, N'S432T5', 10),
    (4, N'F325D4', 5),
    (4, N'D325D4', 4),
    (5, N'G432G6', 20),
    (5, N'H542F5', 20),
    (6, N'А112Т4', 2),
    (6, N'G843H5', 2),
    (7, N'C346F5', 3),
    (7, N'F256G6', 3),
    (8, N'F325D4', 1),
    (8, N'G432G6', 1),
    (9, N'J532V5', 5),
    (9, N'F256G6', 1),
    (10, N'F256G6', 5),
    (10, N'J532V5', 5)
) AS v (OrderId, Article, Quantity)
JOIN Products p ON p.Article = v.Article;
GO

-- Контроль: ожидаем 3 / 2 / 1 / 5 / 5 / 7 / 36 / 10 / 10 / 10 / 20
SELECT (SELECT COUNT(*) FROM UserRoles) AS Roles, (SELECT COUNT(*) FROM OrderStatuses) AS Statuses, (SELECT COUNT(*) FROM Units) AS Units,
       (SELECT COUNT(*) FROM Categories) AS Categories, (SELECT COUNT(*) FROM Suppliers) AS Suppliers, (SELECT COUNT(*) FROM Manufacturers) AS Manufacturers,
       (SELECT COUNT(*) FROM PickupPoints) AS PickupPoints, (SELECT COUNT(*) FROM Users) AS Users, (SELECT COUNT(*) FROM Products) AS Products,
       (SELECT COUNT(*) FROM Orders) AS Orders, (SELECT COUNT(*) FROM OrderItems) AS OrderItems;
GO