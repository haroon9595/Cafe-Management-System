select * from items
alter table items add Stock NVARCHAR(20)  ;
drop table Items
CREATE TABLE Items (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    OriginalPrice DECIMAL(10, 2) NOT NULL,
    DiscountPrice DECIMAL(10, 2) NOT NULL,
    CategoryName NVARCHAR(50) NOT NULL,
    Stock INT NOT NULL,              -- Stock quantity
    Status NVARCHAR(20) NOT NULL,    -- "Available" or "Unavailable"
    Discount DECIMAL(5, 2) NULL      -- Optional discount, e.g., 10.50 means 10.5%
);
 
