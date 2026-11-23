-- Hvis begge datoer findes, må slutdatoen ikke være før startdatoen.
ALTER TABLE dbo.Trip
ADD CONSTRAINT CK_Trip_DateRange
CHECK (StartDate IS NULL OR EndDate IS NULL OR EndDate >= StartDate);

-- Review-rating skal være mellem 1 og 6.
ALTER TABLE dbo.Review
ADD CONSTRAINT CK_Review_Stars
CHECK (Stars BETWEEN 1 AND 6);