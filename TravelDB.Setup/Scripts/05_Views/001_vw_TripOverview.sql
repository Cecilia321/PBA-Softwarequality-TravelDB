-- Viser hver rejse med status, varighed og byer.
-- Test: SELECT * FROM dbo.vw_TripOverview;

CREATE OR ALTER VIEW dbo.vw_TripOverview
AS
SELECT
    t.Id AS TripId,
    t.StartDate,
    t.EndDate,

    CASE
        WHEN t.StartDate IS NULL
          OR t.EndDate IS NULL
        THEN 0
        ELSE DATEDIFF(
            DAY,
            t.StartDate,
            t.EndDate
        ) + 1
    END AS DurationDays,

    CASE
        WHEN t.IsCompleted = 1
        THEN N'Gennemført'
        ELSE N'Planlagt'
    END AS TripStatus,

    cs.Cities,

    ISNULL(cs.CityCount, 0) AS CityCount

FROM dbo.Trip t

OUTER APPLY
(
    SELECT
        COUNT(*) AS CityCount,

        STRING_AGG(
            CAST(c.Name AS NVARCHAR(MAX)),
            N', '
        ) WITHIN GROUP (
            ORDER BY c.Name
        ) AS Cities

    FROM dbo.TripStop ts

    INNER JOIN dbo.City c
        ON c.Id = ts.City_Id

    WHERE ts.Trip_Id = t.Id
) cs;
GO