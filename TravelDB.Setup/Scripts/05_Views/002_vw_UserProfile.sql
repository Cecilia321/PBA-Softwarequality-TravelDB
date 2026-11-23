-- Viser brugerprofiler med bopæl, alder, rejser og aktivitet.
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
        SELECT COUNT(DISTINCT r.Trip_Id)
        FROM dbo.Review r
        INNER JOIN dbo.Trip t
            ON t.Id = r.Trip_Id
        WHERE r.User_Id = u.Id
          AND t.IsCompleted = 1
    ) AS ReviewedTrips,

    (
        SELECT COUNT(*)
        FROM dbo.Review r
        WHERE r.User_Id = u.Id
    ) AS ReviewCount

FROM dbo.[User] u

INNER JOIN dbo.City c
    ON c.Id = u.City_Id

INNER JOIN dbo.Country co
    ON co.Id = c.Country_Id;
GO
