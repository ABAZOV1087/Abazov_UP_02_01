-- Скрипт создания и заполнения БД ИС ООО «СтройМаркет» (Вариант 3, 3НФ)
CREATE DATABASE BuildingMaterialsDB;
GO
USE BuildingMaterialsDB;
GO

CREATE TABLE Role (
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE [User] (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    RoleID INT NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    MiddleName NVARCHAR(100) NULL,
    Login NVARCHAR(150) NOT NULL UNIQUE,
    Password NVARCHAR(150) NOT NULL,
    CONSTRAINT FK_User_Role FOREIGN KEY (RoleID) REFERENCES Role(RoleID)
);

CREATE TABLE Unit (
    UnitID INT IDENTITY(1,1) PRIMARY KEY,
    UnitName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Supplier (
    SupplierID INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE Manufacturer (
    ManufacturerID INT IDENTITY(1,1) PRIMARY KEY,
    ManufacturerName NVARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE Category (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE Product (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    Article NVARCHAR(50) NOT NULL UNIQUE,
    ProductName NVARCHAR(255) NOT NULL,
    UnitID INT NOT NULL,
    Price DECIMAL(18, 2) NOT NULL CHECK (Price >= 0),
    SupplierID INT NOT NULL,
    ManufacturerID INT NOT NULL,
    CategoryID INT NOT NULL,
    Discount INT NOT NULL DEFAULT 0 CHECK (Discount >= 0 AND Discount <= 100),
    StockQuantity INT NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    Description NVARCHAR(MAX) NULL,
    Photo NVARCHAR(255) NULL,
    CONSTRAINT FK_Product_Unit FOREIGN KEY (UnitID) REFERENCES Unit(UnitID),
    CONSTRAINT FK_Product_Supplier FOREIGN KEY (SupplierID) REFERENCES Supplier(SupplierID),
    CONSTRAINT FK_Product_Manufacturer FOREIGN KEY (ManufacturerID) REFERENCES Manufacturer(ManufacturerID),
    CONSTRAINT FK_Product_Category FOREIGN KEY (CategoryID) REFERENCES Category(CategoryID)
);

CREATE TABLE PickupPoint (
    PickupPointID INT IDENTITY(1,1) PRIMARY KEY,
    Address NVARCHAR(300) NOT NULL
);

CREATE TABLE OrderStatus (
    StatusID INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE [Order] (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    OrderDate DATE NOT NULL,
    DeliveryDate DATE NOT NULL,
    PickupPointID INT NOT NULL,
    UserID INT NULL,
    ReceiveCode INT NOT NULL,
    StatusID INT NOT NULL,
    CONSTRAINT FK_Order_PickupPoint FOREIGN KEY (PickupPointID) REFERENCES PickupPoint(PickupPointID),
    CONSTRAINT FK_Order_User FOREIGN KEY (UserID) REFERENCES [User](UserID),
    CONSTRAINT FK_Order_Status FOREIGN KEY (StatusID) REFERENCES OrderStatus(StatusID)
);

CREATE TABLE OrderProduct (
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    PRIMARY KEY (OrderID, ProductID),
    CONSTRAINT FK_OrderProduct_Order FOREIGN KEY (OrderID) REFERENCES [Order](OrderID) ON DELETE CASCADE,
    CONSTRAINT FK_OrderProduct_Product FOREIGN KEY (ProductID) REFERENCES Product(ProductID) ON DELETE NO ACTION
);
GO

INSERT INTO Role (RoleName) VALUES (N'Администратор');
INSERT INTO Role (RoleName) VALUES (N'Менеджер');
INSERT INTO Role (RoleName) VALUES (N'Авторизированный клиент');

INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (1, N'Ворсин', N'Петр', N'Евгеньевич', N'94d5ous@gmail.com', N'uzWC67');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (1, N'Старикова', N'Елена', N'Павловна', N'uth4iz@mail.com', N'2L6KZG');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (1, N'Одинцов', N'Серафим', N'Артёмович', N'yzls62@outlook.com', N'JlFRCZ');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (2, N'Степанов', N'Михаил', N'Артёмович', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (2, N'Ворсин', N'Петр', N'Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (2, N'Старикова', N'Елена', N'Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (3, N'Михайлюк', N'Анна', N'Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (3, N'Ситдикова', N'Елена', N'Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (3, N'Никифорова', N'Весения', N'Николаевна', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (3, N'Сазонов', N'Руслан', N'Германович', N'4np6se@mail.com', N'AtnDjr');

INSERT INTO Unit (UnitName) VALUES (N'шт.');
INSERT INTO Supplier (SupplierName) VALUES (N'М500');
INSERT INTO Supplier (SupplierName) VALUES (N'Изостронг');
INSERT INTO Supplier (SupplierName) VALUES (N'Knauf');
INSERT INTO Supplier (SupplierName) VALUES (N'MixMaster');
INSERT INTO Supplier (SupplierName) VALUES (N'ЛСР');
INSERT INTO Supplier (SupplierName) VALUES (N'ВОЛМА');
INSERT INTO Supplier (SupplierName) VALUES (N'Vinylon');
INSERT INTO Supplier (SupplierName) VALUES (N'Павловский завод');
INSERT INTO Supplier (SupplierName) VALUES (N'Weber');
INSERT INTO Supplier (SupplierName) VALUES (N'Hesler');
INSERT INTO Supplier (SupplierName) VALUES (N'Armero');
INSERT INTO Supplier (SupplierName) VALUES (N'Wenzo Roma');
INSERT INTO Supplier (SupplierName) VALUES (N'KILIMGRIN');
INSERT INTO Supplier (SupplierName) VALUES (N'Исток');
INSERT INTO Supplier (SupplierName) VALUES (N'RUIZ');
INSERT INTO Supplier (SupplierName) VALUES (N'Husqvarna');
INSERT INTO Supplier (SupplierName) VALUES (N'Delta');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'М500');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Изостронг');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Knauf');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'MixMaster');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'ЛСР');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'ВОЛМА');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Vinylon');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Павловский завод');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Weber');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Hesler');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Armero');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Wenzo Roma');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'KILIMGRIN');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Исток');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'RUIZ');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Husqvarna');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Delta');
INSERT INTO Category (CategoryName) VALUES (N'Общестроительные материалы');
INSERT INTO Category (CategoryName) VALUES (N'Стеновые и фасадные материалы');
INSERT INTO Category (CategoryName) VALUES (N'Сухие строительные смеси и гидроизоляция');
INSERT INTO Category (CategoryName) VALUES (N'Ручной инструмент');
INSERT INTO Category (CategoryName) VALUES (N'Защита лица, глаз, головы');

INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'PMEZMH', N'Цемент', 1, 440.00, 1, 1, 1, 8, 34, N'Цемент Евроцемент М500 Д0 ЦЕМ I 42,5 50 кг', N'PMEZMH.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'BPV4MM', N'Пленка техническая', 1, 8.00, 2, 2, 1, 8, 2, N'Пленка техническая полиэтиленовая Изостронг 60 мк 3 м рукав 1,5 м, пог.м', N'BPV4MM.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'JVL42J', N'Пленка техническая', 1, 13.00, 2, 2, 1, 4, 34, N'Пленка техническая полиэтиленовая Изостронг 100 мк 3 м рукав 1,5 м, пог.м', N'JVL42J.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'F895RB', N'Песок строительный', 1, 102.00, 3, 3, 1, 6, 7, N'Песок строительный 50 кг', N'F895RB.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'3XBOTN', N'Керамзит фракция', 1, 110.00, 4, 4, 1, 5, 21, N'Керамзит фракция 10-20 мм 0,05 куб.м', N'3XBOTN.jpeg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'3L7RCZ', N'Газобетон', 1, 7400.00, 5, 5, 2, 2, 20, N'Газобетон ЛСР 100х250х625 мм D400', N'3L7RCZ.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'S72AM3', N'Пазогребневая плита', 1, 500.00, 6, 6, 2, 5, 35, N'Пазогребневая плита ВОЛМА Гидро 667х500х80 мм полнотелая', N'S72AM3.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'2G3280', N'Угол наружный', 1, 795.00, 7, 7, 2, 9, 20, N'Угол наружный Vinylon 3050 мм серо-голубой', N'2G3280.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'MIO8YV', N'Кирпич', 1, 30.00, 6, 6, 2, 9, 31, N'Кирпич рядовой Боровичи полнотелый М150 250х120х65 мм 1NF', N'MIO8YV.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'UER2QD', N'Скоба для пазогребневой плиты', 1, 25.00, 3, 3, 2, 8, 27, N'Скоба для пазогребневой плиты Knauf С1 120х100 мм', N'UER2QD.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'ZR70B4', N'Кирпич', 1, 16.00, 8, 8, 2, 3, 0, N'Кирпич рядовой силикатный Павловский завод полнотелый М200 250х120х65 мм 1NF', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'LPDDM4', N'Штукатурка гипсовая', 1, 500.00, 3, 3, 3, 6, 38, N'Штукатурка гипсовая Knauf Ротбанд 30 кг', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'LQ48MW', N'Штукатурка гипсовая', 1, 462.00, 9, 9, 3, 6, 33, N'Штукатурка гипсовая Knauf МП-75 машинная 30 кг', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'O43COU', N'Шпаклевка', 1, 750.00, 6, 6, 3, 1, 16, N'Шпаклевка полимерная Weber.vetonit LR + для сухих помещений белая 20 кг', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'M26EXW', N'Клей для плитки, керамогранита и камня', 1, 340.00, 3, 3, 3, 8, 0, N'Клей для плитки, керамогранита и камня Крепс Усиленный серый (класс С1) 25 кг', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'K0YACK', N'Смесь цементно-песчаная', 1, 160.00, 4, 4, 3, 8, 19, N'Смесь цементно-песчаная (ЦПС) 300 по ТУ MixMaster Универсал 25 кг', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'ASPXSG', N'Ровнитель', 1, 711.00, 9, 9, 3, 10, 20, N'Ровнитель (наливной пол) финишный Weber.vetonit 4100 самовыравнивающийся высокопрочный 20 кг', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'ZKQ5FF', N'Лезвие для ножа', 1, 65.00, 10, 10, 4, 6, 6, N'Лезвие для ножа Hesler 18 мм прямое (10 шт.)', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'4WZEOT', N'Лезвие для ножа', 1, 110.00, 11, 11, 4, 6, 17, N'Лезвие для ножа Armero 18 мм прямое (10 шт.)', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'4JR1HN', N'Шпатель', 1, 26.00, 10, 10, 4, 6, 7, N'Шпатель малярный 100 мм с пластиковой ручкой', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'Z3XFSP', N'Нож строительный', 1, 63.00, 10, 10, 4, 8, 5, N'Нож строительный Hesler 18 мм с ломающимся лезвием пластиковый корпус', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'I6MH89', N'Валик', 1, 326.00, 12, 12, 4, 12, 3, N'Валик Wenzo Roma полиакрил 250 мм ворс 18 мм для красок грунтов и антисептиков на водной основе с рукояткой', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'83M5ME', N'Кисть', 1, 122.00, 11, 11, 4, 9, 26, N'Кисть плоская смешанная щетина 100х12 мм для красок и антисептиков на водной основе', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'61PGH3', N'Очки защитные', 1, 184.00, 13, 13, 5, 6, 25, N'Очки защитные Delta Plus KILIMANDJARO (KILIMGRIN) открытые с прозрачными линзами', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'GN6ICZ', N'Каска защитная', 1, 154.00, 14, 14, 5, 15, 8, N'Каска защитная Исток (КАС001О) оранжевая', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'Z3LO0U', N'Очки защитные', 1, 228.00, 15, 15, 5, 9, 11, N'Очки защитные Delta Plus RUIZ (RUIZ1VI) закрытые с прозрачными линзами', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'QHNOKR', N'Маска защитная', 1, 251.00, 14, 14, 5, 2, 22, N'Маска защитная Исток (ЩИТ001) ударопрочная и термостойкая', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'EQ6RKO', N'Подшлемник', 1, 36.00, 16, 16, 5, 17, 22, N'Подшлемник для каски одноразовый', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'81F1WG', N'Каска защитная', 1, 1500.00, 17, 17, 5, 2, 13, N'Каска защитная Delta Plus BASEBALL DIAMOND V UP (DIAM5UPBCFLBS) белая', NULL);
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'0YGHZ7', N'Очки защитные', 1, 700.00, 16, 16, 5, 9, 36, N'Очки защитные Husqvarna Clear (5449638-01) открытые с прозрачными линзами', NULL);

INSERT INTO PickupPoint (Address) VALUES (N'420151, г. Лесной, ул. Вишневая, 32');
INSERT INTO PickupPoint (Address) VALUES (N'125061, г. Лесной, ул. Подгорная, 8');
INSERT INTO PickupPoint (Address) VALUES (N'630370, г. Лесной, ул. Шоссейная, 24');
INSERT INTO PickupPoint (Address) VALUES (N'400562, г. Лесной, ул. Зеленая, 32');
INSERT INTO PickupPoint (Address) VALUES (N'614510, г. Лесной, ул. Маяковского, 47');
INSERT INTO PickupPoint (Address) VALUES (N'410542, г. Лесной, ул. Светлая, 46');
INSERT INTO PickupPoint (Address) VALUES (N'620839, г. Лесной, ул. Цветочная, 8');
INSERT INTO PickupPoint (Address) VALUES (N'443890, г. Лесной, ул. Коммунистическая, 1');
INSERT INTO PickupPoint (Address) VALUES (N'603379, г. Лесной, ул. Спортивная, 46');
INSERT INTO PickupPoint (Address) VALUES (N'603721, г. Лесной, ул. Гоголя, 41');
INSERT INTO PickupPoint (Address) VALUES (N'410172, г. Лесной, ул. Северная, 13');
INSERT INTO PickupPoint (Address) VALUES (N'614611, г. Лесной, ул. Молодежная, 50');
INSERT INTO PickupPoint (Address) VALUES (N'454311, г.Лесной, ул. Новая, 19');
INSERT INTO PickupPoint (Address) VALUES (N'660007, г.Лесной, ул. Октябрьская, 19');
INSERT INTO PickupPoint (Address) VALUES (N'603036, г. Лесной, ул. Садовая, 4');
INSERT INTO PickupPoint (Address) VALUES (N'394060, г.Лесной, ул. Фрунзе, 43');
INSERT INTO PickupPoint (Address) VALUES (N'410661, г. Лесной, ул. Школьная, 50');
INSERT INTO PickupPoint (Address) VALUES (N'625590, г. Лесной, ул. Коммунистическая, 20');
INSERT INTO PickupPoint (Address) VALUES (N'625683, г. Лесной, ул. 8 Марта');
INSERT INTO PickupPoint (Address) VALUES (N'450983, г.Лесной, ул. Комсомольская, 26');
INSERT INTO PickupPoint (Address) VALUES (N'394782, г. Лесной, ул. Чехова, 3');
INSERT INTO PickupPoint (Address) VALUES (N'603002, г. Лесной, ул. Дзержинского, 28');
INSERT INTO PickupPoint (Address) VALUES (N'450558, г. Лесной, ул. Набережная, 30');
INSERT INTO PickupPoint (Address) VALUES (N'344288, г. Лесной, ул. Чехова, 1');
INSERT INTO PickupPoint (Address) VALUES (N'614164, г.Лесной,  ул. Степная, 30');
INSERT INTO PickupPoint (Address) VALUES (N'394242, г. Лесной, ул. Коммунистическая, 43');
INSERT INTO PickupPoint (Address) VALUES (N'660540, г. Лесной, ул. Солнечная, 25');
INSERT INTO PickupPoint (Address) VALUES (N'125837, г. Лесной, ул. Шоссейная, 40');
INSERT INTO PickupPoint (Address) VALUES (N'125703, г. Лесной, ул. Партизанская, 49');
INSERT INTO PickupPoint (Address) VALUES (N'625283, г. Лесной, ул. Победы, 46');
INSERT INTO PickupPoint (Address) VALUES (N'614753, г. Лесной, ул. Полевая, 35');
INSERT INTO PickupPoint (Address) VALUES (N'426030, г. Лесной, ул. Маяковского, 44');
INSERT INTO PickupPoint (Address) VALUES (N'450375, г. Лесной ул. Клубная, 44');
INSERT INTO PickupPoint (Address) VALUES (N'625560, г. Лесной, ул. Некрасова, 12');
INSERT INTO PickupPoint (Address) VALUES (N'630201, г. Лесной, ул. Комсомольская, 17');
INSERT INTO PickupPoint (Address) VALUES (N'190949, г. Лесной, ул. Мичурина, 26');

INSERT INTO OrderStatus (StatusName) VALUES (N'Завершен');
INSERT INTO OrderStatus (StatusName) VALUES (N'Новый');

INSERT INTO [Order] (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID) VALUES ('2025-02-27', '2025-04-20', 1, 7, 901, 1);
INSERT INTO [Order] (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID) VALUES ('2024-09-28', '2025-04-21', 11, 8, 902, 1);
INSERT INTO [Order] (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID) VALUES ('2025-03-21', '2025-04-22', 2, 9, 903, 1);
INSERT INTO [Order] (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID) VALUES ('2025-02-20', '2025-04-23', 11, 10, 904, 1);
INSERT INTO [Order] (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID) VALUES ('2025-03-17', '2025-04-24', 2, 7, 905, 1);
INSERT INTO [Order] (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID) VALUES ('2025-03-01', '2025-04-25', 15, 8, 906, 1);
INSERT INTO [Order] (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID) VALUES ('2025-02-28', '2025-04-26', 3, 9, 907, 1);
INSERT INTO [Order] (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID) VALUES ('2025-03-31', '2025-04-27', 19, 10, 908, 2);
INSERT INTO [Order] (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID) VALUES ('2025-04-02', '2025-04-28', 5, 9, 909, 2);
INSERT INTO [Order] (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID) VALUES ('2025-04-03', '2025-04-29', 19, 10, 910, 2);

INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (1, 1, 2);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (1, 2, 2);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (2, 3, 1);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (2, 4, 1);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (3, 5, 10);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (3, 6, 10);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (4, 7, 5);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (4, 8, 4);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (5, 9, 2);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (5, 10, 2);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (6, 11, 1);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (6, 12, 1);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (7, 13, 10);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (7, 14, 10);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (8, 15, 5);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (8, 16, 4);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (9, 17, 5);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (9, 18, 1);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (10, 19, 5);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (10, 20, 5);
GO