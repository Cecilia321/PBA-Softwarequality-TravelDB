-- Hvis begge datoer findes, skal slutdatoen være mindst én dag efter startdatoen.
ALTER TABLE dbo.Trip
ADD CONSTRAINT CK_Trip_DateRange
CHECK (StartDate IS NULL OR EndDate IS NULL OR EndDate >= DATEADD(DAY, 1, StartDate));

-- 0 planlagt, 1 startet, 2 gennemført. Nye rejser starter som planlagt.
ALTER TABLE dbo.Trip
ADD CONSTRAINT CK_Trip_TripStatus
CHECK (TripStatus IN (0, 1, 2));

ALTER TABLE dbo.Trip
ADD CONSTRAINT DF_Trip_TripStatus
DEFAULT (0) FOR TripStatus;

-- Nye konti er almindelige brugere, indtil feltet sættes til administrator.
ALTER TABLE dbo.UserAccount
ADD CONSTRAINT DF_UserAccount_IsAdmin
DEFAULT (0) FOR IsAdmin;
