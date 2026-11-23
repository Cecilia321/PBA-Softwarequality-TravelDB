--Tilføje en uniqe constraint på Normalized User
ALTER TABLE dbo.UserAccount
ADD CONSTRAINT UQ_UserAccount_NormalizedUserName 
UNIQUE (NormalizedUserName);