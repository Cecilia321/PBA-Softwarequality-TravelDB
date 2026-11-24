CREATE TABLE dbo.Country (
    Id INT IDENTITY(1,1),
    Continent_Id INT,
    Name NVARCHAR(64),
    Alpha2Code Char(2)
);