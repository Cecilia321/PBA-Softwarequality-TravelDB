-- Viser statistik for hver by med rejser, aktiviteter og anmeldelser.
-- Test: SELECT * FROM dbo.vw_DestinationStats;

CREATE OR ALTER VIEW dbo.vw_DestinationStats
AS
SELECT
    c.Id AS CityId,

    c.Name AS City,

    co.Name AS Country,

    con.Name AS Continent,

    ISNULL(
        ts.TripCount,
        0
    ) AS TripCount,

    ISNULL(
        ts.CompletedTripCount,
        0
    ) AS CompletedTripCount,

    (
        SELECT
            CAST(
                AVG(
                    CAST(r.Stars AS DECIMAL(4, 2))
                )
                AS DECIMAL(3, 1)
            )
        FROM dbo.Review r

        WHERE r.Trip_Id IN
        (
            SELECT stop.Trip_Id
            FROM dbo.TripStop stop
            WHERE stop.City_Id = c.Id
        )
    ) AS AvgStars

FROM dbo.City c

INNER JOIN dbo.Country co
    ON co.Id = c.Country_Id

INNER JOIN dbo.Continent con
    ON con.Id = co.Continent_Id

OUTER APPLY
(
    SELECT
        COUNT(*) AS TripCount,

        COUNT(
            CASE
                WHEN t.IsCompleted = 1
                THEN 1
            END
        ) AS CompletedTripCount

    FROM dbo.TripStop stop

    INNER JOIN dbo.Trip t
        ON t.Id = stop.Trip_Id

    WHERE stop.City_Id = c.Id
) ts;
GO