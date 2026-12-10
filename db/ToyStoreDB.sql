-- Скрипт создания и заполнения БД ИС ООО «МирИгрушек» (3НФ)
CREATE DATABASE ToyStoreDB;
GO
USE ToyStoreDB;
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
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (2, N'Михайлюк', N'Анна', N'Вячеславовна', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (2, N'Ситдикова', N'Елена', N'Анатольевна', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (2, N'Никифорова', N'Весения', N'Николаевна', N'wpmrc3do@tutanota.com', N'RSbvHv');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (3, N'Степанов', N'Михаил', N'Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (3, N'Ворсин', N'Петр', N'Евгеньевич', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (3, N'Старикова', N'Елена', N'Павловна', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO [User] (RoleID, LastName, FirstName, MiddleName, Login, Password) VALUES (3, N'Сазонов', N'Руслан', N'Германович', N'4np6se@mail.com', N'AtnDjr');

INSERT INTO Unit (UnitName) VALUES (N'шт.');
INSERT INTO Supplier (SupplierName) VALUES (N'Pikeshop');
INSERT INTO Supplier (SupplierName) VALUES (N'Playbig');
INSERT INTO Supplier (SupplierName) VALUES (N'Knauf');
INSERT INTO Supplier (SupplierName) VALUES (N'CHILITOY');
INSERT INTO Supplier (SupplierName) VALUES (N'Vinylon');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'ABSпластик');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'BambiniFelici');
INSERT INTO Manufacturer (ManufacturerName) VALUES (N'Junion');
INSERT INTO Category (CategoryName) VALUES (N'Игровой набор');
INSERT INTO Category (CategoryName) VALUES (N'Конструктор');
INSERT INTO Category (CategoryName) VALUES (N'Детский музыкальный инструмент');
INSERT INTO Category (CategoryName) VALUES (N'Машинка');

INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'PMEZMH', N'Детский игровой набор машинок Щенячий патруль / Dogs mini . 9 героев + 9 инерфионных машинок', 1, 1414.00, 1, 1, 1, 22, 50, N'Детский набор машинок с героями мультсериала «Щенячий патруль» подойдет как для мальчиков, так и для девочек. В детский набор входит 9 фигурок щенков спасателей.', N'1.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'BPV4MM', N'Конструктор Гарри Поттер Сова Букля 630 деталей совместим с lego harry potter, лего совместимый)', 1, 771.00, 2, 1, 2, 15, 26, N'Коллекционная модель Букля состоит из множества потрясающих элементов, а также специального механизма внутри. С его помощью можно плавно поднимать-опускать крылья птицы.', N'2.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'JVL42J', N'Музыкальные инструменты для детей, ксилофон, барабаны, развивающие игрушки, игрушки для детей', 1, 2750.00, 2, 2, 3, 15, 0, N'Откройте мир музыки для вашего ребенка с этой уникальной игрушкой! Это многофункциональное музыкальное чудо объединяет в себе всё, что нужно для творческого развития.', N'3.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'F895RB', N'Машинка игрушка диско шар светящаяся музыкальная', 1, 368.00, 3, 1, 4, 6, 7, N'Светящаяся музыкальная машина с диско шаром переливается разными цветами, играет ритмичные мелодии, объезжает препятствия и крутится, поэтому с ней точно не будет скучно.', N'4.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'3XBOTN', N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track, с машинкой и удобным хранением, HTK16', 1, 3426.00, 3, 2, 1, 10, 21, N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track - это уникальная игра, которая позволит вам испытать себя и своих друзей в скорости и ловкости. Этот набор состоит из металлической дорожки с циклоном, которая создает потрясающий эффект и добавляет дополнительную сложность в игру.', N'5.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'3L7RCZ', N'Игровой набор с деревянными машинками Стройплощадка Кран-Паркс, Junion', 1, 7400.00, 3, 3, 1, 15, 0, N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', N'6.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'S72AM3', N'Синтезатор детский с микрофоном 61 клавиша', 1, 1749.00, 4, 3, 3, 10, 35, N'Откройте для ребенка дверь в мир музыки с детским синтезатором! Этот компактный инструмент с микрофоном станет верным другом для юных музыкантов, помогая им развивать творческий потенциал и получать удовольствие от игры.', N'7.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'2G3280', N'Деревянный игровой набор JUNION Стройплощадка "Кран-Паркс" с подъёмным, строительным краном и машинками, 18 предметов, подвижные элементы', 1, 1624.00, 5, 3, 1, 9, 20, N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', N'8.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'MIO8YV', N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', 1, 305.00, 5, 2, 3, 9, 31, N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', N'9.jpg');
INSERT INTO Product (Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo) VALUES (N'UER2QD', N'Большой набор опытов и экспериментов для детей 14 в 1', 1, 2506.00, 5, 2, 1, 8, 27, N'Большой набор опытов и экспериментов для детей 14 в 1', N'10.jpg');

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
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (6, 1, 2);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (6, 2, 2);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (7, 3, 1);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (7, 4, 1);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (8, 5, 10);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (8, 6, 10);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (9, 7, 5);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (9, 8, 4);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (10, 9, 2);
INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES (10, 10, 2);
GO