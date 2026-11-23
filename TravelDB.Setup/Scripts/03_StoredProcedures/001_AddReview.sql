--------------------------------------------------
-- 1. STORED PROCEDURE: AddReview
--------------------------------------------------
-- Opretter en anmeldelse af en gennemført rejse.
-- Kontrollerer:
-- 1. Rejsen findes
-- 2. Brugeren findes
-- 3. Rejsen er gennemført
-- 4. Stjerner er mellem 1 og 6
-- 5. Anmeldelsen indeholder tekst

CREATE OR ALTER PROCEDURE dbo.AddReview
    @TripId INT,
    @UserId INT,
    @Content NVARCHAR(MAX),
    @Stars TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- Kontrollér at rejsen findes
    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Trip
        WHERE Id = @TripId
    )
    BEGIN
        THROW 51001, N'Rejsen findes ikke.', 1;
    END;

    -- Kontrollér at brugeren findes
    IF NOT EXISTS (
        SELECT 1
        FROM dbo.[User]
        WHERE Id = @UserId
    )
    BEGIN
        THROW 51002, N'Brugeren findes ikke.', 1;
    END;

    -- Kontrollér at rejsen er gennemført
    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Trip
        WHERE Id = @TripId
          AND IsCompleted = 1
    )
    BEGIN
        THROW 51004,
            N'Rejsen skal være gennemført før den kan anmeldes.',
            1;
    END;

    -- Kontrollér antal stjerner
    IF @Stars IS NULL OR @Stars NOT BETWEEN 1 AND 6
    BEGIN
        THROW 51005,
            N'Antal stjerner skal være mellem 1 og 6.',
            1;
    END;

    -- Kontrollér anmeldelsens indhold
    IF @Content IS NULL
       OR LEN(TRIM(@Content)) = 0
       OR LEN(@Content) > 1024
    BEGIN
        THROW 51006,
            N'Anmeldelsen skal indeholde 1 til 1024 tegn.',
            1;
    END;

    INSERT INTO dbo.Review
        (Trip_Id, User_Id, Content, Stars)
    VALUES
        (@TripId, @UserId, @Content, @Stars);
END;
GO