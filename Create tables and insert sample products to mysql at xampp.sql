CREATE DATABASE gadgethub;

USE gadgethub;

CREATE TABLE Products (
    ProductID INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Brand VARCHAR(50),
    Color VARCHAR(30),
    Size VARCHAR(30),
    Price DECIMAL(10,2) NOT NULL,
    Details VARCHAR(255)
);

CREATE TABLE Administrators (
    AdminID INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(100),
    ContactNumber VARCHAR(20),
    Email VARCHAR(100)
);

CREATE TABLE Distributors (
    DistributorID INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    CompanyName VARCHAR(100),
    ContactNumber VARCHAR(20),
    Email VARCHAR(100)
);

CREATE TABLE Customers (
    CustomerID INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(100),
    Email VARCHAR(100),
    Address VARCHAR(255),
    ContactNumber VARCHAR(20)
);

CREATE TABLE Cart (
    CartID INT AUTO_INCREMENT PRIMARY KEY,
    CustomerID INT NOT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID) ON DELETE CASCADE
);

CREATE TABLE CartItems (
    CartItemID INT AUTO_INCREMENT PRIMARY KEY,
    CartID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    FOREIGN KEY (CartID) REFERENCES Cart(CartID) ON DELETE CASCADE,
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID) ON DELETE CASCADE
);

CREATE TABLE CustomerOrders (
    OrderID INT AUTO_INCREMENT PRIMARY KEY,
    CustomerID INT NOT NULL,
    OrderDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    Status ENUM('Pending', 'Confirmed', 'Processing', 'Completed', 'Cancelled') DEFAULT 'Pending',
    TotalAmount DECIMAL(10,2),
    EstimatedDeliveryDate DATE DEFAULT NULL,
    OrderAddress VARCHAR(255),
    ContactNumber VARCHAR(20),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID) ON DELETE CASCADE
);

CREATE TABLE CustomerOrderItems (
    OrderItemID INT AUTO_INCREMENT PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(10,2),
    FOREIGN KEY (OrderID) REFERENCES CustomerOrders(OrderID) ON DELETE CASCADE,
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID) ON DELETE CASCADE
);

CREATE TABLE QuotationRequests (
    RequestID INT AUTO_INCREMENT PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    NeededQuantity INT NOT NULL,
    Status ENUM('Pending', 'Completed') DEFAULT 'Pending',
    FOREIGN KEY (OrderID) REFERENCES CustomerOrders(OrderID) ON DELETE CASCADE,
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID) ON DELETE CASCADE
);

CREATE TABLE Quotations (
    QuotationID INT AUTO_INCREMENT PRIMARY KEY,
    RequestID INT NOT NULL,
    DistributorID INT NOT NULL,
    QuotationDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    PricePerUnit DECIMAL(10,2) NOT NULL,
    QuantityAvailable INT NOT NULL,
    EstimatedDeliveryDays INT,
    FOREIGN KEY (RequestID) REFERENCES QuotationRequests(RequestID) ON DELETE CASCADE,
    FOREIGN KEY (DistributorID) REFERENCES Distributors(DistributorID) ON DELETE CASCADE
);

CREATE TABLE DistributorOrders (
    DistributorOrderID INT AUTO_INCREMENT PRIMARY KEY,
    QuotationID INT NOT NULL,
    DistributorID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    CustomerOrderID INT NOT NULL,
    OrderDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    Status ENUM('Pending', 'Confirmed', 'Shipped' , 'Cancelled') DEFAULT 'Pending',
    DistributorOrderRef VARCHAR(50),
    FOREIGN KEY (QuotationID) REFERENCES Quotations(QuotationID) ON DELETE CASCADE,
    FOREIGN KEY (DistributorID) REFERENCES Distributors(DistributorID) ON DELETE CASCADE,
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID) ON DELETE CASCADE,
    FOREIGN KEY (CustomerOrderID) REFERENCES CustomerOrders(OrderID) ON DELETE CASCADE
);

CREATE TABLE Notifications (
    NotificationID INT AUTO_INCREMENT PRIMARY KEY,
    CustomerID INT NOT NULL,
    Message VARCHAR(255),
    ReadStatus BOOLEAN DEFAULT FALSE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID) ON DELETE CASCADE
);

-- Insert sample products 
INSERT INTO Products (Name, Brand, Color, Size, Price, Details)
VALUES
('Smartphone X1', 'TechBrand', 'Black', '6.1"', 185000.00, 'Latest smartphone with OLED display'),
('Wireless Earbuds Pro', 'SoundPro', 'White', 'One Size', 18500.00, 'Noise-cancelling wireless earbuds with charging case'),
('Smartwatch S2', 'TimeTech', 'Silver', '42mm', 42000.00, 'Fitness tracking smartwatch with heart rate monitor'),
('Bluetooth Speaker Mini', 'AudioMax', 'Blue', 'Small', 9500.00, 'Portable Bluetooth speaker with deep bass'),
('Laptop Pro 15', 'CompuTech', 'Gray', '15"', 395000.00, 'High-performance laptop for professionals'),
('Tablet Z10', 'TabWorld', 'Gold', '10.5"', 95000.00, 'Lightweight tablet with stylus support'),
('Gaming Mouse GX', 'Gamerz', 'Black', 'Standard', 8500.00, 'RGB gaming mouse with 8 programmable buttons'),
('Mechanical Keyboard MK1', 'KeyMaster', 'Black', 'Full Size', 18500.00, 'Mechanical keyboard with blue switches'),
('4K Monitor Ultra', 'ViewPro', 'Black', '27"', 85000.00, 'Ultra HD 4K monitor with HDR support'),
('External SSD 1TB', 'DataFast', 'Silver', '1TB', 32000.00, 'Portable 1TB SSD with USB-C'),
('Fitness Tracker FitBand', 'HealthPlus', 'Red', 'One Size', 9500.00, 'Waterproof fitness tracker with sleep monitor'),
('Wireless Charger Pad', 'ChargeIt', 'White', 'Standard', 3500.00, 'Fast wireless charging pad for smartphones'),
('Action Camera 4K', 'CamGo', 'Black', 'Compact', 42000.00, '4K action camera with waterproof case'),
('VR Headset Lite', 'VirtualX', 'Black', 'Adjustable', 65000.00, 'Lightweight VR headset for immersive gaming'),
('Smart Home Hub', 'HomeSmart', 'White', 'Standard', 18500.00, 'Central hub for smart home devices'),
('Noise Cancelling Headphones', 'SoundPro', 'Silver', 'Over-Ear', 32000.00, 'Wireless headphones with active noise cancellation'),
('Portable Projector', 'VisionMax', 'White', 'Mini', 65000.00, 'Mini portable projector with HDMI input'),
('Smart Light Bulb', 'BrightHome', 'Multi', 'E27', 2500.00, 'WiFi-enabled smart LED bulb with color change'),
('USB-C Hub 7-in-1', 'ConnectX', 'Gray', 'One Size', 6500.00, '7-in-1 USB-C hub for laptops'),
('Smart Door Lock', 'SecureHome', 'Silver', 'Standard', 32000.00, 'Keyless smart door lock with app control'),
('Wireless Security Camera', 'SafeCam', 'White', 'Outdoor', 18500.00, '1080p wireless security camera with night vision'),
('Bluetooth Tracker', 'FindMe', 'Blue', 'Mini', 3500.00, 'Bluetooth tracker for keys and bags'),
('E-Reader 7"', 'BookTech', 'Black', '7"', 18500.00, 'E-ink e-reader with adjustable backlight'),
('Smart Thermostat', 'EcoTemp', 'White', 'Standard', 32000.00, 'WiFi smart thermostat with app control'),
('Dash Cam HD', 'DriveSafe', 'Black', 'Compact', 9500.00, 'Full HD dash cam with loop recording'),
('Wireless Gaming Controller', 'GamePro', 'Black', 'Standard', 9500.00, 'Wireless controller for PC and consoles'),
('Smart Plug WiFi', 'PlugSmart', 'White', 'Standard', 2500.00, 'WiFi smart plug with energy monitoring'),
('Robot Vacuum', 'CleanBot', 'White', 'Standard', 95000.00, 'Smart robot vacuum with app scheduling'),
('Digital Photo Frame', 'Memories', 'Black', '10"', 18500.00, '10-inch digital photo frame with WiFi'),
('Portable Power Bank', 'ChargeIt', 'Black', '10000mAh', 3500.00, 'Portable power bank with fast charging'),
('Smart Scale', 'HealthPlus', 'White', 'Standard', 6500.00, 'Bluetooth smart scale with body composition'),
('Wireless Presenter', 'PresentX', 'Black', 'Standard', 3500.00, 'Wireless presenter with laser pointer'),
('Streaming Stick 4K', 'StreamPro', 'Black', 'One Size', 9500.00, '4K streaming stick with voice remote'),
('Smart Coffee Maker', 'BrewSmart', 'Silver', '1.5L', 32000.00, 'WiFi-enabled smart coffee maker'),
('Electric Toothbrush', 'SmileTech', 'White', 'Standard', 3500.00, 'Rechargeable electric toothbrush with timer'),
('Smart Water Bottle', 'HydroSmart', 'Blue', '600ml', 2500.00, 'Smart water bottle with hydration reminders'),
('Wireless Mouse', 'ClickPro', 'Gray', 'Standard', 2500.00, 'Ergonomic wireless mouse'),
('Laptop Cooling Pad', 'CoolTech', 'Black', '15"', 3500.00, 'Laptop cooling pad with dual fans'),
('Smart Alarm Clock', 'WakeUp', 'White', 'Standard', 6500.00, 'Smart alarm clock with sunrise simulation'),
('USB Desk Fan', 'Breeze', 'Blue', 'Mini', 2000.00, 'USB-powered mini desk fan');

-- Default administrator and 3 distributors will be automatically added at the first run of the API