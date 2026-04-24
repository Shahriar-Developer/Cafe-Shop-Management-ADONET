USE master 
CREATE DATABASE CafeShopManagementDB; 
GO 
 
USE CafeShopManagementDB; 
GO 
 
CREATE TABLE ProductCategory ( 
    ProductCategoryId INT PRIMARY KEY IDENTITY(1,1), 
    ProductCategoryName NVARCHAR(100) NOT NULL, 
    ProductCategoryDescription NVARCHAR(250) 
); 
GO 
--drop table ProductCategory
--go
 -- Product Table 
  
USE CafeShopManagementDB;

CREATE TABLE Product ( 
    ProductId INT PRIMARY KEY IDENTITY(1,1), 
    ProductName NVARCHAR(200) NOT NULL, 
    Unit NVARCHAR(50) NOT NULL, 
    UnitPrice DECIMAL(18,2) NOT NULL, 
    AvailableQuantity INT NOT NULL, 
    ProductImage NVARCHAR(500) NULL, 
    ProductCategoryId INT NOT NULL, 
    CONSTRAINT FK_Product_Category FOREIGN KEY (ProductCategoryId)  
        REFERENCES ProductCategory(ProductCategoryId) 
); 
GO 
--drop table Product 
--go
 -- Sample Data 
  
USE CafeShopManagementDB; 
INSERT INTO ProductCategory (ProductCategoryName, ProductCategoryDescription) 
VALUES  
    ('Coffee', 'Premium coffee varieties from espresso to specialty blends'), 
    ('Snacks Item', 'Crispy fried snacks and appetizers freshly prepared'), 
    ('Dessert & Bakery', 'Decadent cakes, pastries and sweet treats'),
    ('Beverages', 'Refreshing cold and hot drink selections'),
    ('Sandwich', 'Gourmet sandwiches with fresh ingredients'),
    ('Pasta & Noodles', 'Italian and Asian pasta varieties'),
    ('Breakfast Items', 'Morning special meals and toast combinations');
     
GO 
 
INSERT INTO Product (ProductName, Unit, UnitPrice, AvailableQuantity, ProductImage, ProductCategoryId) 
VALUES  
    ('Ice Coffee', 'Cup', 350.00, 500, NULL, 1), 
    ('Fajita', 'Piece', 120.00, 1000, NULL, 2), 
    ('Cream Cake', 'Piece', 350.00, 200, NULL, 3),
    ('Espresso', 'Cup', 250.00, 400, NULL, 1),
    ('Americano', 'Cup', 200.00, 350, NULL, 1),
    ('Latte', 'Cup', 300.00, 450, NULL, 1),
    ('Mocha', 'Cup', 350.00, 300, NULL, 1),
    ('Samosa', 'Piece', 80.00, 600, NULL, 2),
    ('Pakora', 'Piece', 100.00, 500, NULL, 2),
    ('Spring Roll', 'Piece', 90.00, 400, NULL, 2),
    ('Chocolate Cake', 'Piece', 400.00, 150, NULL, 3),
    ('Cheesecake', 'Piece', 420.00, 120, NULL, 3),
    ('Strawberry Cake', 'Piece', 380.00, 180, NULL, 3),
    ('Iced Tea', 'Cup', 180.00, 600, NULL, 4),
    ('Mango Juice', 'Glass', 220.00, 400, NULL, 4),
    ('Orange Juice', 'Glass', 200.00, 450, NULL, 4),
    ('Soft Drink', 'Bottle', 150.00, 800, NULL, 4),
    ('Chicken Sandwich', 'Piece', 280.00, 250, NULL, 5),
    ('Beef Sandwich', 'Piece', 320.00, 200, NULL, 5),
    ('Veggie Sandwich', 'Piece', 200.00, 300, NULL, 5),
    ('Cappuccino', 'Cup', 320.00, 380, NULL, 1),
    ('Macchiato', 'Cup', 280.00, 420, NULL, 1),
    ('Flat White', 'Cup', 300.00, 360, NULL, 1),
    ('Irish Coffee', 'Cup', 380.00, 250, NULL, 1),
    ('Cold Brew Coffee', 'Cup', 280.00, 320, NULL, 1),
    ('French Press Coffee', 'Cup', 350.00, 290, NULL, 1),
    ('Onion Pakora', 'Piece', 90.00, 550, NULL, 2),
    ('Vegetable Pakora', 'Piece', 100.00, 480, NULL, 2),
    ('Cheese Ball', 'Piece', 110.00, 420, NULL, 2),
    ('French Fries', 'Portion', 85.00, 650, NULL, 2),
    ('Fried Chicken Wings', 'Piece', 95.00, 580, NULL, 2),
    ('Tempura Shrimp', 'Piece', 140.00, 350, NULL, 2),
    ('Choco Lava Cake', 'Piece', 450.00, 200, NULL, 3),
    ('Carrot Cake', 'Piece', 380.00, 160, NULL, 3),
    ('Red Velvet Cake', 'Piece', 420.00, 140, NULL, 3),
    ('New York Cheesecake', 'Piece', 480.00, 100, NULL, 3),
    ('Tiramisu', 'Piece', 420.00, 130, NULL, 3),
    ('Brownies', 'Piece', 180.00, 350, NULL, 3),
    ('Apple Pie', 'Piece', 320.00, 180, NULL, 3),
    ('Lemon Tart', 'Piece', 300.00, 150, NULL, 3),
    ('Iced Lemon Tea', 'Cup', 160.00, 520, NULL, 4),
    ('Iced Coffee with Vanilla', 'Cup', 320.00, 410, NULL, 4),
    ('Smoothie - Strawberry', 'Glass', 240.00, 380, NULL, 4),
    ('Smoothie - Mango', 'Glass', 250.00, 360, NULL, 4),
    ('Fresh Lime Juice', 'Glass', 120.00, 600, NULL, 4),
    ('Watermelon Juice', 'Glass', 140.00, 480, NULL, 4),
    ('Banana Shake', 'Glass', 200.00, 420, NULL, 4),
    ('Chocolate Shake', 'Glass', 220.00, 390, NULL, 4),
    ('Iced Chocolate', 'Cup', 280.00, 440, NULL, 4),
    ('Mineral Water', 'Bottle', 50.00, 1200, NULL, 4),
    ('Grilled Chicken Sandwich', 'Piece', 320.00, 210, NULL, 5),
    ('Turkey Sandwich', 'Piece', 300.00, 180, NULL, 5),
    ('Tuna Sandwich', 'Piece', 280.00, 190, NULL, 5),
    ('Paneer Sandwich', 'Piece', 260.00, 220, NULL, 5),
    ('Egg Sandwich', 'Piece', 180.00, 280, NULL, 5),
    ('Club Sandwich', 'Piece', 400.00, 150, NULL, 5),
    ('Spaghetti Carbonara', 'Plate', 380.00, 120, NULL, 6),
    ('Penne Arrabbiata', 'Plate', 350.00, 110, NULL, 6),
    ('Fettuccine Alfredo', 'Plate', 400.00, 100, NULL, 6),
    ('Lasagna Bolognese', 'Plate', 450.00, 90, NULL, 6),
    ('Pad Thai', 'Plate', 320.00, 140, NULL, 6),
    ('Chow Mein', 'Plate', 280.00, 160, NULL, 6),
    ('Ramen', 'Bowl', 350.00, 130, NULL, 6),
    ('Fried Rice', 'Plate', 260.00, 180, NULL, 6),
    ('Butter Naan', 'Piece', 90.00, 400, NULL, 7),
    ('Garlic Naan', 'Piece', 100.00, 380, NULL, 7),
    ('Cheese Naan', 'Piece', 120.00, 320, NULL, 7),
    ('Scrambled Eggs', 'Plate', 180.00, 280, NULL, 7),
    ('Fried Eggs', 'Plate', 160.00, 300, NULL, 7),
    ('Omelet with Cheese', 'Plate', 220.00, 240, NULL, 7),
    ('French Toast', 'Plate', 260.00, 220, NULL, 7),
    ('Pancakes with Syrup', 'Plate', 300.00, 190, NULL, 7),
    ('Mushroom Toast', 'Plate', 240.00, 260, NULL, 7),
    ('Avocado Toast', 'Plate', 280.00, 200, NULL, 7);
GO 
 
 
SELECT * FROM ProductCategory 
SELECT * FROM Product 
 
 
USE CafeShopManagementDB 
CREATE TABLE Customer ( 
  
    CustomerId INT PRIMARY KEY IDENTITY(1,1), 
    CustomerName NVARCHAR(200) NOT NULL, 
    ContactNumber NVARCHAR(20) NOT NULL, 
    ContactAddress NVARCHAR(500) NOT NULL, 
    CreatedDate DATETIME DEFAULT GETDATE() 
); 
GO 
 
USE CafeShopManagementDB 
CREATE TABLE Orders ( 
    OrderId INT PRIMARY KEY IDENTITY(1,1), 
    CustomerId INT NOT NULL, 
    OrderDate DATETIME DEFAULT GETDATE(), 
    TotalAmount DECIMAL(18,2) NOT NULL, 
    CONSTRAINT FK_Orders_Customer FOREIGN KEY (CustomerId) REFERENCES Customer(CustomerId) 
); 
GO 
 
USE CafeShopManagementDB 
CREATE TABLE OrderDetails ( 
    OrderDetailId INT PRIMARY KEY IDENTITY(1,1), 
    OrderId INT NOT NULL, 
    ProductId INT NOT NULL, 
    OrderQuantity INT NOT NULL, 
    UnitPrice DECIMAL(18,2) NOT NULL, 
    Amount DECIMAL(18,2) NOT NULL, 
    CONSTRAINT FK_OrderDetails_Order FOREIGN KEY (OrderId) REFERENCES Orders(OrderId) ON DELETE CASCADE, 
    CONSTRAINT FK_OrderDetails_Product FOREIGN KEY (ProductId) REFERENCES Product(ProductId) 
); 
GO 
 -- Sample Customer Data 
USE CafeShopManagementDB 
INSERT INTO Customer (CustomerName, ContactNumber, ContactAddress) 
VALUES  
    ('Md. Karim', '01712345678', 'Dhaka, Bangladesh'), 
    ('Fatema Akter', '01823456789', 'Chittagong, Bangladesh'), 
    ('Abdul Rahman', '01934567890', 'Sylhet, Bangladesh'),
    ('Shahriar Hossain', '01645123789', 'Dhaka, Mirpur'),
    ('Nusrat Faria', '01756234890', 'Dhaka, Gulshan'),
    ('Rashed Khan', '01867345901', 'Chittagong, Halishahar'),
    ('Aisha Begum', '01978456012', 'Sylhet, Zindabazar'),
    ('Mohammad Ali', '01589567123', 'Khulna, Khulshala'),
    ('Shumona Das', '01690678234', 'Rajshahi, Lalbagh'),
    ('Rafiqul Islam', '01701789345', 'Barisal, Kawran Bazar'),
    ('Yasmin Khan', '01812890456', 'Narayanganj, Siddeshwari'),
    ('Hassan Ahmed', '01923901567', 'Mymensingh, Krishnanagar'),
    ('Priya Sharma', '01534012678', 'Dhaka, Banani');
GO 
 