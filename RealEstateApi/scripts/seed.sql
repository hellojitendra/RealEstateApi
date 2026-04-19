-- Seed script for RealEstateDb

INSERT INTO Categories ([Name], [ImageUrl]) VALUES
('Apartment','https://example.com/images/apartment.jpg'),
('House','https://example.com/images/house.jpg'),
('Plot','https://example.com/images/plot.jpg');

INSERT INTO Users ([Name], [Email], [Phone], [Password]) VALUES
('Alice','alice@example.com','1234567890','Password123!'),
('Bob','bob@example.com','0987654321','Password123!');

-- The property insert assumes the Category and User ids are 1 and 1/2 respectively; adjust as needed.
INSERT INTO Properties ([Name],[Detail],[Address],[ImageUrl],[Price],[IsTrending],[CategoryId],[UserId]) VALUES
('Sea View Apartment','2BHK with sea view','123 Ocean Drive','https://example.com/images/prop1.jpg',250000,1,1,1),
('Cozy Family House','4 bedroom family house','45 Maple Street','https://example.com/images/prop2.jpg',450000,0,2,2);
