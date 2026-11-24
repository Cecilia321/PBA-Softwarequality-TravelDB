ALTER TABLE dbo.Country
ADD CONSTRAINT FK_Country_Continent_ContinentId
FOREIGN KEY (Continent_Id) REFERENCES dbo.Continent(Id);

ALTER TABLE dbo.City
ADD CONSTRAINT FK_City_Country_CountryId
FOREIGN KEY (Country_Id) REFERENCES dbo.Country(Id);

ALTER TABLE dbo.[User]
ADD CONSTRAINT FK_User_City_CityId
FOREIGN KEY (City_Id) REFERENCES dbo.City(Id);

ALTER TABLE dbo.TripStop
ADD CONSTRAINT FK_TripStop_City_CityId
FOREIGN KEY (City_Id) REFERENCES dbo.City(Id);

-- Sletter alle stop på rejsen, når selve rejsen slettes.
ALTER TABLE dbo.TripStop
ADD CONSTRAINT FK_TripStop_Trip_TripId
FOREIGN KEY (Trip_Id) REFERENCES dbo.Trip(Id) ON DELETE CASCADE;

-- Sletter anmeldelser af rejsen, når rejsen slettes.
ALTER TABLE dbo.Review
ADD CONSTRAINT FK_Review_Trip_TripId
FOREIGN KEY (Trip_Id) REFERENCES dbo.Trip(Id) ON DELETE CASCADE;

ALTER TABLE dbo.Review
ADD CONSTRAINT FK_Review_User_UserId
FOREIGN KEY (User_Id) REFERENCES dbo.[User](Id);

ALTER TABLE dbo.UserAccount
ADD CONSTRAINT FK_UserAccount_User_TravelUserId
FOREIGN KEY (TravelUser_Id) REFERENCES dbo.[User](Id)
ON DELETE CASCADE;

ALTER TABLE dbo.Trip
ADD CONSTRAINT FK_Trip_User_UserId
FOREIGN KEY (User_Id) REFERENCES dbo.[User](Id);