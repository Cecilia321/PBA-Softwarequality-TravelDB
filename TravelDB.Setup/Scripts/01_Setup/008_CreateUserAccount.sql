    CREATE TABLE dbo.UserAccount (
        Id INT IDENTITY(1,1),
        TravelUser_Id INT,
        UserName NVARCHAR(128),
        NormalizedUserName NVARCHAR(128),
        PasswordHash NVARCHAR(512),
        IsAdmin BIT
    );