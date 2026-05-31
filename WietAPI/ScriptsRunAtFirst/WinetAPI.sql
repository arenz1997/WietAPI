CREATE DATABASE WietAPI

GO

USE WietAPI

GO

CREATE TABLE Restaurants
(
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    Address INT NOT NULL,
    ContactNumber NVARCHAR(50) NULL,
    HoursOfOperation NVARCHAR(50) NULL
)

GO

CREATE TABLE Addresses
(
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StreetNumber NVARCHAR(50) NULL,
    AddressLine1 NVARCHAR(150) NOT NULL,
    AddressLine2 NVARCHAR(150) NULL,
    City NVARCHAR(50) NOT NULL,
    State NVARCHAR(50) NULL,
    Postal NVARCHAR(50) NULL,
    Country NVARCHAR(50) NOT NULL
)

GO

CREATE TABLE Players
(
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    DOB DATE NOT NULL,
    PrimaryAddress INT NOT NULL,
    AlternateAddress INT NULL,
    OfficeAddress INT NULL,
    MobileNumber NVARCHAR(50) NULL,
    Email NVARCHAR(50) NULL,
    DriversLicense NVARCHAR(50) NULL,
    Passport NVARCHAR(50) NULL
    CONSTRAINT FK_PrimaryAddress FOREIGN KEY (PrimaryAddress) REFERENCES Addresses(Id),
    CONSTRAINT FK_AlternateAddress FOREIGN KEY (AlternateAddress) REFERENCES Addresses(Id),
    CONSTRAINT FK_OfficeAddress FOREIGN KEY (OfficeAddress) REFERENCES Addresses(Id)
)

GO

CREATE TABLE RestaurantPlayerMemberships
(
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    RestaurantId INT NOT NULL,
    PlayerId INT NOT NULL
    CONSTRAINT FK_Membership_Restaurants FOREIGN KEY (RestaurantId) REFERENCES Restaurants(Id),
    CONSTRAINT FK_Membership_Players FOREIGN KEY (PlayerId) REFERENCES Players(Id)
)

GO

CREATE TABLE PlayersFavoriteRestaurants
(
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    RestaurantId INT NOT NULL,
    PlayerId INT NOT NULL
    CONSTRAINT FK_Favorite_Restaurants FOREIGN KEY (RestaurantId) REFERENCES Restaurants(Id),
    CONSTRAINT FK_Favorite_Players FOREIGN KEY (PlayerId) REFERENCES Players(Id)
)

GO

--Procedures
GO

CREATE OR ALTER PROCEDURE pr_SaveRestaurant
    @Name NVARCHAR(50),
    @Address INT,
    @ContactNumber NVARCHAR(50) = NULL,
    @HoursOfOperation NVARCHAR(50) = NULL
AS
BEGIN
    INSERT INTO Restaurants (Name, Address, ContactNumber, HoursOfOperation)
    VALUES (@Name, @Address, @ContactNumber, @HoursOfOperation);

    SELECT Id, Name, Address, ContactNumber, HoursOfOperation
    FROM Restaurants
    WHERE Id = SCOPE_IDENTITY();
END

GO

CREATE OR ALTER PROCEDURE pr_SavePlayer
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @DOB DATE,
    @PrimaryStreetNumber NVARCHAR(50) = NULL,
    @PrimaryAddressLine1 NVARCHAR(150),
    @PrimaryAddressLine2 NVARCHAR(150) = NULL,
    @PrimaryCity NVARCHAR(50),
    @PrimaryState NVARCHAR(50) = NULL,
    @PrimaryPostal NVARCHAR(50) = NULL,
    @PrimaryCountry NVARCHAR(50),
    @AlternateStreetNumber NVARCHAR(50) = NULL,
    @AlternateAddressLine1 NVARCHAR(150) = NULL,
    @AlternateAddressLine2 NVARCHAR(150) = NULL,
    @AlternateCity NVARCHAR(50) = NULL,
    @AlternateState NVARCHAR(50) = NULL,
    @AlternatePostal NVARCHAR(50) = NULL,
    @AlternateCountry NVARCHAR(50) = NULL,
    @OfficeStreetNumber NVARCHAR(50) = NULL,
    @OfficeAddressLine1 NVARCHAR(150) = NULL,
    @OfficeAddressLine2 NVARCHAR(150) = NULL,
    @OfficeCity NVARCHAR(50) = NULL,
    @OfficeState NVARCHAR(50) = NULL,
    @OfficePostal NVARCHAR(50) = NULL,
    @OfficeCountry NVARCHAR(50) = NULL,
    @MobileNumber NVARCHAR(50) = NULL,
    @Email NVARCHAR(50) = NULL,
    @DriversLicense NVARCHAR(50) = NULL,
    @Passport NVARCHAR(50) = NULL
AS
BEGIN
    DECLARE @PrimaryAddressId INT;
    DECLARE @AlternateAddressId INT = NULL;
    DECLARE @OfficeAddressId INT = NULL;

    BEGIN TRANSACTION;

    INSERT INTO Addresses (StreetNumber, AddressLine1, AddressLine2, City, State, Postal, Country)
    VALUES (@PrimaryStreetNumber, @PrimaryAddressLine1, @PrimaryAddressLine2, @PrimaryCity, @PrimaryState, @PrimaryPostal, @PrimaryCountry);
    SET @PrimaryAddressId = CONVERT(INT, SCOPE_IDENTITY());

    IF @AlternateAddressLine1 IS NOT NULL AND @AlternateCity IS NOT NULL AND @AlternateCountry IS NOT NULL
    BEGIN
        INSERT INTO Addresses (StreetNumber, AddressLine1, AddressLine2, City, State, Postal, Country)
        VALUES (@AlternateStreetNumber, @AlternateAddressLine1, @AlternateAddressLine2, @AlternateCity, @AlternateState, @AlternatePostal, @AlternateCountry);
        SET @AlternateAddressId = CONVERT(INT, SCOPE_IDENTITY());
    END

    IF @OfficeAddressLine1 IS NOT NULL AND @OfficeCity IS NOT NULL AND @OfficeCountry IS NOT NULL
    BEGIN
        INSERT INTO Addresses (StreetNumber, AddressLine1, AddressLine2, City, State, Postal, Country)
        VALUES (@OfficeStreetNumber, @OfficeAddressLine1, @OfficeAddressLine2, @OfficeCity, @OfficeState, @OfficePostal, @OfficeCountry);
        SET @OfficeAddressId = CONVERT(INT, SCOPE_IDENTITY());
    END

    INSERT INTO Players (Name, DOB, PrimaryAddress, AlternateAddress, OfficeAddress, MobileNumber, Email, DriversLicense, Passport)
    VALUES(@FirstName+' '+@LastName, @DOB, @PrimaryAddressId, @AlternateAddressId, @OfficeAddressId, @MobileNumber, @Email, @DriversLicense, @Passport);

    DECLARE @PlayerId INT = CONVERT(INT, SCOPE_IDENTITY());

    COMMIT TRANSACTION;

    SELECT P.Id, P.Name, P.DOB, P.MobileNumber, P.Email, P.DriversLicense, P.Passport,
           PA.Id AS PrimaryAddressId, PA.StreetNumber AS PrimaryStreetNumber, PA.AddressLine1 AS PrimaryAddressLine1,
           PA.AddressLine2 AS PrimaryAddressLine2, PA.City AS PrimaryCity, PA.State AS PrimaryState, PA.Postal AS PrimaryPostal, PA.Country AS PrimaryCountry,
           
           AA.Id AS AlternateAddressId, AA.StreetNumber AS AlternateStreetNumber, AA.AddressLine1 AS AlternateAddressLine1,
           AA.AddressLine2 AS AlternateAddressLine2, AA.City AS AlternateCity, AA.State AS AlternateState, AA.Postal AS AlternatePostal, AA.Country AS AlternateCountry,
           
           OA.Id AS OfficeAddressId, OA.StreetNumber AS OfficeStreetNumber, OA.AddressLine1 AS OfficeAddressLine1,
           OA.AddressLine2 AS OfficeAddressLine2, OA.City AS OfficeCity, OA.State AS OfficeState, OA.Postal AS OfficePostal, OA.Country AS OfficeCountry
    FROM Players P
    INNER JOIN Addresses PA ON PA.Id = P.PrimaryAddress
    LEFT JOIN Addresses AA ON AA.Id = P.AlternateAddress
    LEFT JOIN Addresses OA ON OA.Id = P.OfficeAddress
    WHERE P.Id = @PlayerId;
END

GO

CREATE OR ALTER PROCEDURE pr_SaveRestaurantPlayerMembership
    @RestaurantId INT,
    @PlayerId INT
AS
BEGIN
    IF NOT EXISTS (SELECT * FROM Restaurants WHERE Id = @RestaurantId)
    THROW 50001, 'Restaurant does not exist.', 1;

    IF NOT EXISTS (SELECT * FROM Players WHERE Id = @PlayerId)
    THROW 50002, 'Player does not exist.', 1;

    IF NOT EXISTS (SELECT * FROM RestaurantPlayerMemberships
                   WHERE RestaurantId = @RestaurantId AND PlayerId = @PlayerId)
    BEGIN
        INSERT INTO RestaurantPlayerMemberships (RestaurantId, PlayerId)
        VALUES (@RestaurantId, @PlayerId);
    END

    SELECT Id, RestaurantId, PlayerId FROM RestaurantPlayerMemberships
    WHERE RestaurantId = @RestaurantId AND PlayerId = @PlayerId;
END

GO

CREATE OR ALTER PROCEDURE pr_SavePlayerFavoriteRestaurant
    @RestaurantId INT,
    @PlayerId INT
AS
BEGIN
    IF NOT EXISTS (SELECT * FROM Restaurants WHERE Id = @RestaurantId)
    THROW 50003, 'Restaurant does not exist.', 1;

    IF NOT EXISTS (SELECT * FROM Players WHERE Id = @PlayerId)
    THROW 50004, 'Player does not exist.', 1;

    IF NOT EXISTS (SELECT * FROM PlayersFavoriteRestaurants
                   WHERE RestaurantId = @RestaurantId AND PlayerId = @PlayerId)
    BEGIN
        INSERT INTO PlayersFavoriteRestaurants (RestaurantId, PlayerId)
        VALUES (@RestaurantId, @PlayerId);
    END

    SELECT * FROM PlayersFavoriteRestaurants
    WHERE RestaurantId = @RestaurantId AND PlayerId = @PlayerId;
END

GO

CREATE OR ALTER PROCEDURE pr_GetRestaurantsByName
    @Name NVARCHAR(50)
AS
BEGIN
    SELECT Id, Name, Address, ContactNumber, HoursOfOperation
    FROM Restaurants
    WHERE Name LIKE '%' + @Name + '%'
    ORDER BY Name;
END

GO

CREATE OR ALTER PROCEDURE pr_GetPlayersByName
    @FirstName NVARCHAR(50) = NULL,
    @LastName NVARCHAR(50) = NULL
AS
BEGIN
    SELECT P.Id, P.Name, P.DOB, P.MobileNumber, P.Email, P.DriversLicense, P.Passport,
           PA.Id AS PrimaryAddressId, PA.StreetNumber AS PrimaryStreetNumber, PA.AddressLine1 AS PrimaryAddressLine1,
           PA.AddressLine2 AS PrimaryAddressLine2, PA.City AS PrimaryCity, PA.State AS PrimaryState, PA.Postal AS PrimaryPostal, PA.Country AS PrimaryCountry,
        
           AA.Id AS AlternateAddressId, AA.StreetNumber AS AlternateStreetNumber, AA.AddressLine1 AS AlternateAddressLine1,
           AA.AddressLine2 AS AlternateAddressLine2, AA.City AS AlternateCity, AA.State AS AlternateState, AA.Postal AS AlternatePostal, AA.Country AS AlternateCountry,
        
           OA.Id AS OfficeAddressId, OA.StreetNumber AS OfficeStreetNumber, OA.AddressLine1 AS OfficeAddressLine1,
           OA.AddressLine2 AS OfficeAddressLine2, OA.City AS OfficeCity, OA.State AS OfficeState, OA.Postal AS OfficePostal, OA.Country AS OfficeCountry
    FROM Players P
    INNER JOIN Addresses PA ON PA.Id = P.PrimaryAddress
    LEFT JOIN Addresses AA ON AA.Id = P.AlternateAddress
    LEFT JOIN Addresses OA ON OA.Id = P.OfficeAddress
    WHERE P.Name LIKE '%' + @FirstName + ' ' + @LastName +'%'
    ORDER BY P.Name;
END

GO

CREATE OR ALTER PROCEDURE pr_GetPlayerMembershipsByCompleteName
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50)
AS
BEGIN
    SELECT P.Id, P.Name,P.DOB, P.MobileNumber, P.Email, P.DriversLicense, P.Passport,
           R.Id, R.Name, R.Address, R.ContactNumber, R.HoursOfOperation,
           CAST(CASE WHEN F.Id IS NULL THEN 0 ELSE 1 END AS BIT) AS IsFavouriteRestaurant, CAST(1 AS BIT) AS Linked
    FROM Players P
    INNER JOIN RestaurantPlayerMemberships m ON M.PlayerId = P.Id
    INNER JOIN Restaurants r ON R.Id = M.RestaurantId
    LEFT JOIN PlayersFavoriteRestaurants F ON F.PlayerId = P.Id AND F.RestaurantId = R.Id
    WHERE P.Name LIKE '%' + @FirstName + ' ' + @LastName +'%'
    ORDER BY R.Name;
END

GO

CREATE OR ALTER PROCEDURE pr_GetPlayerFavoriteRestaurantsByCompleteName
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50)
AS
BEGIN
    SELECT P.Id, P.Name,P.DOB, P.MobileNumber, P.Email, P.DriversLicense, P.Passport,
        R.Id, R.Name, R.Address, R.ContactNumber, R.HoursOfOperation,
        CAST(1 AS BIT) AS IsFavouriteRestaurant, CAST(CASE WHEN M.Id IS NULL THEN 0 ELSE 1 END AS BIT) AS Linked
    FROM Players P
    INNER JOIN PlayersFavoriteRestaurants F ON F.PlayerId = P.Id
    INNER JOIN Restaurants R ON R.Id = F.RestaurantId
    LEFT JOIN RestaurantPlayerMemberships M ON M.PlayerId = P.Id AND M.RestaurantId = R.Id
    WHERE P.Name LIKE '%' + @FirstName + ' ' + @LastName +'%'
    ORDER BY R.Name;
END

GO

CREATE OR ALTER PROCEDURE pr_GetRestaurantMembershipCountByAge
    @RestaurantName NVARCHAR(50),
    @Age INT
AS
BEGIN
    SELECT R.Id, R.Name, R.Address, R.ContactNumber, R.HoursOfOperation, COUNT(P.Id) AS NumberOfPlayers
    FROM Restaurants R
    LEFT JOIN RestaurantPlayerMemberships M ON M.RestaurantId = R.Id
    LEFT JOIN Players P ON P.Id = M.PlayerId
    
    AND DATEDIFF(YEAR, P.DOB, CAST(GETDATE() AS DATE))
            - CASE
                WHEN DATEADD(YEAR, DATEDIFF(YEAR, P.DOB, CAST(GETDATE() AS DATE)), P.DOB) > CAST(GETDATE() AS DATE)
                THEN 1 ELSE 0
              END >= @Age
    WHERE R.Name LIKE '%' + @RestaurantName + '%'
    GROUP BY R.Id, R.Name, R.Address, R.ContactNumber, R.HoursOfOperation
    ORDER BY R.Name;
END
GO