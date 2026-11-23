-- 3. FUNCTION: GetAmountOfTripsByUser

CREATE OR ALTER FUNCTION dbo.GetAmountOfTripsByUser
(
    @UserId INT
)
RETURNS INT
AS
BEGIN
    DECLARE @TripCount INT;

    SELECT @TripCount =
        COUNT(DISTINCT r.Trip_Id)
    FROM dbo.Review r
    INNER JOIN dbo.Trip t
        ON t.Id = r.Trip_Id
    WHERE r.User_Id = @UserId
      AND t.IsCompleted = 1;

    RETURN @TripCount;
END;
GO