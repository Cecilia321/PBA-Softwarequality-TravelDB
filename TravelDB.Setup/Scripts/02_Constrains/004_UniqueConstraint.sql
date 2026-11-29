SET QUOTED_IDENTIFIER ON;
--Tilføje en uniqe constraint på Normalized User
ALTER TABLE dbo.UserAccount
ADD CONSTRAINT UQ_UserAccount_NormalizedUserName 
UNIQUE (NormalizedUserName);

-- Ensure each external country is stored only once
CREATE UNIQUE INDEX UX_Country_Alpha2Code
ON dbo.Country(Alpha2Code)
WHERE Alpha2Code IS NOT NULL;

-- Ensure each external city is stored only once
CREATE UNIQUE INDEX UX_City_ExternalCityId
ON dbo.City(ExternalCityId)
WHERE ExternalCityId IS NOT NULL;