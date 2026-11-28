CREATE TABLE dbo.Trip (
    Id INT IDENTITY(1,1),
    User_Id INT,
    StartDate DATETIME2,
    EndDate DATETIME2,
    IsCompleted BIT,
    TripStatus TINYINT,
    ExperienceNotes NVARCHAR(1024),
    PlanNotes NVARCHAR(1024)
);