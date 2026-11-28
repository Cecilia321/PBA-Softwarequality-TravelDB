
-- Viser brugerprofiler med bopæl, alder og rejser.
-- Test: SELECT * FROM dbo.vw_UserProfile;

CREATE OR ALTER VIEW dbo.vw_UserProfile
AS
SELECT
    u.Id AS UserId,

    CONCAT(
        u.FirstName,
        N' ',
        u.LastName
    ) AS FullName,

    DATEDIFF(
        YEAR,
        u.Birthday,
        CAST(GETDATE() AS DATE)
    )
    -
    CASE
        WHEN DATEADD(
            YEAR,
            DATEDIFF(
                YEAR,
                u.Birthday,
                CAST(GETDATE() AS DATE)
            ),
            u.Birthday
        ) > CAST(GETDATE() AS DATE)
        THEN 1
        ELSE 0
    END AS Age,

    c.Name AS HomeCity,

    co.Name AS HomeCountry,

    u.CreatedAt AS MemberSince,

    (
        SELECT COUNT(*)
        FROM dbo.Trip t
        WHERE t.User_Id = u.Id
          AND t.IsCompleted = 1
    ) AS CompletedTrips,

    (
        SELECT COUNT(*)
        FROM dbo.Trip t
        WHERE t.User_Id = u.Id
          AND t.IsCompleted = 0
    ) AS PlannedTrips,

    (
        SELECT COUNT(DISTINCT city.Country_Id)
        FROM dbo.Trip t
        INNER JOIN dbo.TripStop stop
            ON stop.Trip_Id = t.Id
        INNER JOIN dbo.City city
            ON city.Id = stop.City_Id
        WHERE t.User_Id = u.Id
          AND t.IsCompleted = 1
    ) AS VisitedCountryCount

FROM dbo.[User] u

INNER JOIN dbo.City c
    ON c.Id = u.City_Id

INNER JOIN dbo.Country co
    ON co.Id = c.Country_Id;
GO
