SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Gemmer de oprettede ID'er
    DECLARE @Users TABLE (
        Nr INT PRIMARY KEY,
        UserId INT
    );

    DECLARE @Trips TABLE (
        Nr INT PRIMARY KEY,
        TripId INT
    );

    DECLARE @Destinations TABLE (
        Nr INT PRIMARY KEY,
        ContinentName NVARCHAR(64),
        CountryName NVARCHAR(64),
        Alpha2Code CHAR(2),
        CityName NVARCHAR(64),
        ExternalCityId INT,
        CityId INT NULL
);

    DECLARE @Today DATE = CAST(GETDATE() AS DATE);

    --------------------------------------------------
    -- 1. KONTINENTER
    --------------------------------------------------

    INSERT INTO dbo.Continent (Name)
    SELECT v.Name
    FROM (VALUES
        (N'Europe'),
        (N'Asia'),
        (N'North America'),
        (N'South America'),
        (N'Africa'),
        (N'Oceania')
    ) AS v(Name)
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.Continent c
        WHERE c.Name = v.Name
    );

    --------------------------------------------------
    -- 2. DESTINATIONER
    --------------------------------------------------

    INSERT INTO @Destinations
        (Nr, ContinentName, CountryName, Alpha2Code, CityName, ExternalCityId)
    VALUES
        (1,  N'Europe',        N'Denmark',        'DK', N'Copenhagen',   2618425),
        (2,  N'Europe',        N'Denmark',        'DK', N'Aarhus',       2624652),
        (3,  N'Europe',        N'Sweden',         'SE', N'Stockholm',    2673730),
        (4,  N'Europe',        N'Norway',         'NO', N'Oslo',         3143244),
        (5,  N'Europe',        N'Germany',        'DE', N'Berlin',       2950159),
        (6,  N'Europe',        N'France',         'FR', N'Paris',        2988507),
        (7,  N'Europe',        N'Italy',          'IT', N'Rome',         3169070),
        (8,  N'Europe',        N'Spain',          'ES', N'Barcelona',    3128760),
        (9,  N'Europe',        N'Portugal',       'PT', N'Lisbon',       2267057),
        (10, N'Europe',        N'Netherlands',    'NL', N'Amsterdam',    2759794),
        (11, N'Europe',        N'United Kingdom', 'GB', N'London',       2643743),
        (12, N'Europe',        N'Czechia',        'CZ', N'Prague',       3067696),
        (13, N'Asia',          N'Japan',          'JP', N'Tokyo',        1850147),
        (14, N'Asia',          N'Thailand',       'TH', N'Bangkok',      1609350),
        (15, N'Asia',          N'South Korea',    'KR', N'Seoul',        1835848),
        (16, N'North America', N'United States',  'US', N'New York',     5128581),
        (17, N'North America', N'Canada',         'CA', N'Vancouver',    6173331),
        (18, N'South America', N'Argentina',      'AR', N'Buenos Aires', 3435910),
        (19, N'Africa',        N'Morocco',        'MA', N'Marrakesh',    2542997),
        (20, N'Oceania',       N'Australia',      'AU', N'Sydney',       2147714);

    --------------------------------------------------
    -- 3. LANDE
    --------------------------------------------------

    INSERT INTO dbo.Country (Continent_Id, Name, Alpha2Code)
    SELECT DISTINCT c.Id, d.CountryName, d.Alpha2Code
    FROM @Destinations d
    JOIN dbo.Continent c
        ON c.Name = d.ContinentName
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.Country co
        WHERE co.Name = d.CountryName
            AND co.Continent_Id = c.Id
    );

    --------------------------------------------------
    -- 4. BYER
    --------------------------------------------------

    INSERT INTO dbo.City (Country_Id, Name, ExternalCityId)
    SELECT DISTINCT co.Id, d.CityName, d.ExternalCityId
    FROM @Destinations d
    JOIN dbo.Continent c
        ON c.Name = d.ContinentName
    JOIN dbo.Country co
        ON co.Name = d.CountryName
        AND co.Continent_Id = c.Id
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.City ci
        WHERE ci.Name = d.CityName
            AND ci.Country_Id = co.Id
    );

    -- Find de faktiske by-ID'er
    UPDATE d
    SET CityId = (
        SELECT MIN(ci.Id)
        FROM dbo.City ci
        JOIN dbo.Country co
            ON co.Id = ci.Country_Id
        JOIN dbo.Continent c
            ON c.Id = co.Continent_Id
        WHERE ci.Name = d.CityName
          AND co.Name = d.CountryName
          AND c.Name = d.ContinentName
    )
    FROM @Destinations d;

    --------------------------------------------------
    -- 5. BRUGERE (100)
    --------------------------------------------------

    DECLARE @FirstNames TABLE (
        Nr INT PRIMARY KEY,
        Name NVARCHAR(128)
    );

    DECLARE @LastNames TABLE (
        Nr INT PRIMARY KEY,
        Name NVARCHAR(128)
    );

    INSERT INTO @FirstNames VALUES
        (1, N'Anna'),
        (2, N'Oliver'),
        (3, N'Freja'),
        (4, N'William'),
        (5, N'Emma'),
        (6, N'Noah'),
        (7, N'Alma'),
        (8, N'Oscar'),
        (9, N'Clara'),
        (10, N'Lucas'),
        (11, N'Sofia'),
        (12, N'Emil'),
        (13, N'Ida'),
        (14, N'Victor'),
        (15, N'Laura'),
        (16, N'Elias'),
        (17, N'Maja'),
        (18, N'Felix'),
        (19, N'Asta'),
        (20, N'Adam');

    INSERT INTO @LastNames VALUES
        (1, N'Jensen'),
        (2, N'Nielsen'),
        (3, N'Hansen'),
        (4, N'Andersen'),
        (5, N'Pedersen'),
        (6, N'Christensen'),
        (7, N'Larsen'),
        (8, N'Sørensen'),
        (9, N'Rasmussen'),
        (10, N'Jørgensen'),
        (11, N'Madsen'),
        (12, N'Kristensen'),
        (13, N'Olsen'),
        (14, N'Thomsen'),
        (15, N'Christiansen'),
        (16, N'Poulsen'),
        (17, N'Johansen'),
        (18, N'Møller'),
        (19, N'Mortensen'),
        (20, N'Knudsen');

    DECLARE @Nr INT = 1;
    DECLARE @NewId INT;
    DECLARE @CityId INT;

    WHILE @Nr <= 100
    BEGIN
        SELECT @CityId = CityId
        FROM @Destinations
        WHERE Nr = ((@Nr - 1) % 20) + 1;

        INSERT INTO dbo.[User]
            (FirstName, LastName, Birthday, CreatedAt, City_Id)
        SELECT
            f.Name,
            l.Name,
            DATEADD(DAY, -(@Nr * 73), '2001-09-15'),
            DATEADD(DAY, -(@Nr + 180), SYSUTCDATETIME()),
            @CityId
        FROM @FirstNames f
        CROSS JOIN @LastNames l
        WHERE f.Nr = ((@Nr - 1) % 20) + 1
          AND l.Nr = (
              ((@Nr - 1) / 20 + (@Nr - 1) % 20) % 20
          ) + 1;

        SET @NewId = SCOPE_IDENTITY();

        INSERT INTO @Users (Nr, UserId)
        VALUES (@Nr, @NewId);

        SET @Nr = @Nr + 1;
    END;

    --------------------------------------------------
    -- 6. REJSER (100)
    --------------------------------------------------

    SET @Nr = 1;

    DECLARE @StartDate DATETIME2;
    DECLARE @EndDate DATETIME2;

    WHILE @Nr <= 100
    BEGIN
        IF @Nr <= 60
        BEGIN
            -- Gennemførte rejser i fortiden
            SET @StartDate =
                DATEADD(DAY, -210 + @Nr * 3, @Today);
        END
        ELSE
        BEGIN
            -- Planlagte rejser i fremtiden
            SET @StartDate =
                DATEADD(DAY, (@Nr - 60) * 3, @Today);
        END;

        SET @EndDate =
            DATEADD(DAY, 2 + (@Nr % 8), @StartDate);

        INSERT INTO dbo.Trip
            (
                User_Id,
                StartDate,
                EndDate,
                IsCompleted,
                ExperienceNotes,
                PlanNotes
            )
        VALUES
            (
                (SELECT UserId FROM @Users WHERE Nr = @Nr),
                @StartDate,
                @EndDate,
                CASE WHEN @Nr <= 60 THEN 1 ELSE 0 END,
                CASE
                    WHEN @Nr <= 60
                    THEN N'Great trip with local food, sightseeing and memorable experiences.'
                    ELSE NULL
                END,
                CASE @Nr % 4
                    WHEN 0 THEN N'Visit museums and explore the city.'
                    WHEN 1 THEN N'Book hotel and plan sightseeing.'
                    WHEN 2 THEN N'Explore local restaurants and attractions.'
                    ELSE N'Plan transportation and accommodation.'
                END
            );

        SET @NewId = SCOPE_IDENTITY();

        INSERT INTO @Trips (Nr, TripId)
        VALUES (@Nr, @NewId);

        SET @Nr = @Nr + 1;
    END;

    --------------------------------------------------
    -- 7. REJSESTOP (120)
    --------------------------------------------------

    -- Hver rejse får mindst én by
    INSERT INTO dbo.TripStop (City_Id, Trip_Id)
    SELECT
        d.CityId,
        t.TripId
    FROM @Trips t
    JOIN @Destinations d
        ON d.Nr = ((t.Nr - 1) % 20) + 1;

    -- Hver femte rejse får en ekstra by
    INSERT INTO dbo.TripStop (City_Id, Trip_Id)
    SELECT
        d.CityId,
        t.TripId
    FROM @Trips t
    JOIN @Destinations d
        ON d.Nr = (t.Nr % 20) + 1
    WHERE t.Nr % 5 = 0;

    --------------------------------------------------
    -- 8. ANMELDELSER (50)
    --------------------------------------------------

    -- Kun gennemførte rejser anmeldes
    -- Hver anmeldelse knyttes til en oprettet bruger

    INSERT INTO dbo.Review
        (Trip_Id, User_Id, Content, Stars)
    SELECT
        t.TripId,
        u.UserId,
        CASE t.Nr % 5
            WHEN 0 THEN
                N'Excellent trip! Amazing food and sightseeing.'
            WHEN 1 THEN
                N'Great experience, but transportation was expensive.'
            WHEN 2 THEN
                N'Beautiful destination. Would definitely return.'
            WHEN 3 THEN
                N'Good trip with interesting attractions.'
            ELSE
                N'Fantastic holiday with unforgettable memories.'
        END,
        CAST(2 + (t.Nr % 5) AS TINYINT)
    FROM @Trips t
    JOIN @Users u
        ON u.Nr = t.Nr
    WHERE t.Nr <= 50;

    --------------------------------------------------
    -- 9. BRUGERKONTI (2)
    --------------------------------------------------

    -- Anna
    INSERT INTO dbo.UserAccount
        (
            TravelUser_Id,
            UserName,
            NormalizedUserName,
            PasswordHash
        )
    SELECT
        u.UserId,
        N'anna.test',
        N'ANNA.TEST',
        N'AQAAAAIAAYagAAAAENekIzggAUbAKqLrEqKV4nF6PH7tRT0VZFZ2vJHh3UW2CbotG2reTzmCP6EuqmX1+w=='
    FROM @Users u
    WHERE u.Nr = 1
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.UserAccount
          WHERE NormalizedUserName = N'ANNA.TEST'
      );

    -- Oliver
    INSERT INTO dbo.UserAccount
        (
            TravelUser_Id,
            UserName,
            NormalizedUserName,
            PasswordHash
        )
    SELECT
        u.UserId,
        N'oliver.test',
        N'OLIVER.TEST',
        N'AQAAAAIAAYagAAAAEKEGH5emS9mq/92psze05c3F2p2kCjCI4ej18SYpEDWKWia54fYIukmekaUSoFEQ1Q=='
    FROM @Users u
    WHERE u.Nr = 2
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.UserAccount
          WHERE NormalizedUserName = N'OLIVER.TEST'
      );

    --------------------------------------------------
    -- 10. GEM DATA
    --------------------------------------------------

    COMMIT TRANSACTION;

    PRINT 'Testdata indsat!';

    SELECT
        (SELECT COUNT(*) FROM @Users) AS AddedUsers,
        (SELECT COUNT(*) FROM @Trips) AS AddedTrips,
        (SELECT COUNT(*) FROM @Trips WHERE Nr <= 60) AS CompletedTrips,
        (SELECT COUNT(*) FROM @Trips WHERE Nr > 60) AS PlannedTrips,
        120 AS AddedTripStops,
        50 AS AddedReviews;

END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;