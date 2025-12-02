CREATE DATABASE TaxiDb;  
GO

USE TaxiDb;
GO

CREATE TABLE dbo.Trips
(
    Id                  BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    PickupDateTimeUtc   DATETIME2(0)   NOT NULL, 
    DropoffDateTimeUtc  DATETIME2(0)   NOT NULL, 
    PassengerCount      TINYINT        NOT NULL,
    TripDistance        DECIMAL(9,3)   NOT NULL,
    StoreAndFwdFlag     VARCHAR(3)     NOT NULL,
    PULocationID        SMALLINT       NOT NULL,
    DOLocationID        SMALLINT       NOT NULL,
    FareAmount          DECIMAL(10,2)  NOT NULL,
    TipAmount           DECIMAL(10,2)  NOT NULL,

    TripDurationSeconds AS DATEDIFF(SECOND, PickupDateTimeUtc, DropoffDateTimeUtc)
);
GO

CREATE NONCLUSTERED INDEX IX_Trips_PULocationID_Tip
    ON dbo.Trips (PULocationID)
    INCLUDE (TipAmount);

CREATE NONCLUSTERED INDEX IX_Trips_TripDistance
    ON dbo.Trips (TripDistance DESC);

CREATE NONCLUSTERED INDEX IX_Trips_TripDuration
    ON dbo.Trips (TripDurationSeconds DESC);
GO