CREATE OR ALTER FUNCTION dbo.GetAmountOfTripsByUser
(
    @UserId INT
)
RETURNS INT
AS
BEGIN
    DECLARE @TripCount INT;

    SELECT @TripCount = COUNT(*)
    FROM dbo.Trip
    WHERE User_Id = @UserId
      AND IsCompleted = 1;

    RETURN @TripCount;
END;
GO