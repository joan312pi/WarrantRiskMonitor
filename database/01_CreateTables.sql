CREATE DATABASE WarrantRiskMonitor;
GO

USE WarrantRiskMonitor;
GO

CREATE TABLE dbo.Warrant_Master
(
    Warrant_ID VARCHAR(10) NOT NULL PRIMARY KEY,
    Strike_Price DECIMAL(18,4) NOT NULL,
    Conversion_Ratio DECIMAL(18,4) NOT NULL,
    Warrant_Type VARCHAR(4) NOT NULL,
    Position_Qty INT NOT NULL
);
GO

CREATE TABLE dbo.Warrant_Trial_Log
(
    Log_ID INT IDENTITY(1,1) PRIMARY KEY,
    Warrant_ID VARCHAR(10) NOT NULL,
    Market_Price DECIMAL(18,4) NOT NULL,
    Theory_Price DECIMAL(18,4) NOT NULL,
    Hedge_Qty DECIMAL(18,2) NOT NULL,
    Created_Time DATETIME NOT NULL
        DEFAULT GETDATE(),

    CONSTRAINT FK_Warrant_Trial_Log_Warrant_Master
        FOREIGN KEY (Warrant_ID)
        REFERENCES dbo.Warrant_Master(Warrant_ID)
);
GO