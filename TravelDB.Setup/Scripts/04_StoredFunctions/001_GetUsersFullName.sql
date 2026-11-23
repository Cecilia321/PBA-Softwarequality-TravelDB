-- 2. FUNCTION: GetUsersFullName

CREATE OR ALTER FUNCTION dbo.GetUsersFullName
(
    @UserId INT
)
RETURNS NVARCHAR(255)
AS
BEGIN
    DECLARE @FullName NVARCHAR(255);

    SELECT @FullName =
        CONCAT(FirstName, N' ', LastName)
    FROM dbo.[User]
    WHERE Id = @UserId;

    RETURN @FullName;
END;
GO
