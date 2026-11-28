-- Hvis begge datoer findes, skal slutdatoen være mindst én dag efter startdatoen.
ALTER TABLE dbo.Trip
ADD CONSTRAINT CK_Trip_DateRange
CHECK (StartDate IS NULL OR EndDate IS NULL OR EndDate >= DATEADD(DAY, 1, StartDate));
