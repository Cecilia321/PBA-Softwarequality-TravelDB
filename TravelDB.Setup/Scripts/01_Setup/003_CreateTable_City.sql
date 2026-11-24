CREATE TABLE dbo.City (
    Id INT IDENTITY(1,1),
    Country_Id INT,
    Name NVARCHAR(64),
    ExternalCityId INT
);