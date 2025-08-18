-- ========================================
-- Vehicle
-- ========================================

CREATE TABLE [dbo].[VehicleType] (
    [VehicleTypeId] INT          NOT NULL,
    [TypeName]      VARCHAR (20) NOT NULL,
    PRIMARY KEY CLUSTERED ([VehicleTypeId] ASC),
    UNIQUE NONCLUSTERED ([TypeName] ASC)
);

CREATE TABLE [dbo].[Vehicle] (
    [VehicleId]     INT            IDENTITY (1, 1) NOT NULL,
    [VehicleTypeId] INT            NOT NULL,
    [Brand]         NVARCHAR (100) NOT NULL,
    [Model]         NVARCHAR (100) NOT NULL,
    [VehicleYear]   INT            NOT NULL,
    [CreatedAt]     DATETIME       DEFAULT (sysutcdatetime()) NOT NULL,
    PRIMARY KEY CLUSTERED ([VehicleId] ASC),
    CONSTRAINT [FK_Vehicle_VehicleType] FOREIGN KEY ([VehicleTypeId]) REFERENCES [dbo].[VehicleType] ([VehicleTypeId])
);


GO
CREATE NONCLUSTERED INDEX [IX_Vehicle_VehicleTypeId]
    ON [dbo].[Vehicle]([VehicleTypeId] ASC);



-- ========================================
-- Auction
-- ========================================
CREATE TABLE [dbo].[Auction] (
    [AuctionId]          INT                IDENTITY (1, 1) NOT NULL,
    [RegionCode]         VARCHAR (10)       NOT NULL,
    [VehicleId]          INT                NOT NULL,
    [AuctionDescription] NVARCHAR (500)     NOT NULL,
    [InitialBidAmount]   DECIMAL (11, 2)    NOT NULL,
    [StartDate]          DATETIMEOFFSET (7) NOT NULL,
    [EndDate]            DATETIMEOFFSET (7) NOT NULL,
    [AuctionStatus]      TINYINT            NOT NULL,
    [CreatedAt]          DATETIME           DEFAULT (sysutcdatetime()) NOT NULL,
    PRIMARY KEY CLUSTERED ([AuctionId] ASC),
    CONSTRAINT [FK_Auction_Vehicle] FOREIGN KEY ([VehicleId]) REFERENCES [dbo].[Vehicle] ([VehicleId])
);


GO
CREATE NONCLUSTERED INDEX [IX_Auction_VehicleId]
    ON [dbo].[Auction]([VehicleId] ASC);

-- ========================================
-- Bid
-- ========================================
CREATE TABLE [dbo].[Bid] (
    [BidId]     BIGINT             IDENTITY (1, 1) NOT NULL,
    [AuctionId] INT                NOT NULL,
    [UserId]    INT                NOT NULL,
    [UserRegionCode] VARCHAR (10)  NOT NULL,
    [Amount]    DECIMAL (11, 2)    NOT NULL,
    [BidDate]   DATETIMEOFFSET (7) NOT NULL,
    [BidStatus] TINYINT            NOT NULL,
    [CreatedAt] DATETIME2 (7)      DEFAULT (sysutcdatetime()) NOT NULL,
    PRIMARY KEY CLUSTERED ([BidId] ASC),
    CONSTRAINT [FK_Bid_Auction] FOREIGN KEY ([AuctionId]) REFERENCES [dbo].[Auction] ([AuctionId]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_Bid_AuctionId]
    ON [dbo].[Bid]([AuctionId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Bid_UserAmount]
    ON [dbo].[Bid]([Amount] ASC);


-- ========================================
-- Cross Region Tables
-- ========================================
CREATE TABLE [dbo].[CrossRegionAuction] (
    [AuctionId]          INT                NOT NULL,
    [RegionCode]         VARCHAR (10)       NOT NULL,
    [AuctionDescription] NVARCHAR (500)     NOT NULL,
    [ImageUrl]           NVARCHAR (250)     NOT NULL,
    [InitialBidAmount]   DECIMAL (11, 2)    NOT NULL,
    [StartTime]          DATETIMEOFFSET (7) NOT NULL,
    [EndTime]            DATETIMEOFFSET (7) NOT NULL,
    [AuctionStatus]      TINYINT            NOT NULL,
    [CreatedAt]          DATETIME           NOT NULL,
    PRIMARY KEY CLUSTERED ([AuctionId] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_CrossRegionAuction_Region]
    ON [dbo].[CrossRegionAuction]([RegionCode] ASC);

CREATE TABLE [dbo].[CrossRegionBids] (
    [BidId]      BIGINT             IDENTITY (1, 1) NOT NULL,
    [AuctionId]  INT                NOT NULL,
    [RegionCode] VARCHAR (10)       NOT NULL,
    [UserId]     INT                NOT NULL,
    [Amount]     DECIMAL (11, 2)    NOT NULL,
    [BidDate]    DATETIMEOFFSET (7) NOT NULL,
    [BidStatus]  TINYINT            NOT NULL,
    PRIMARY KEY CLUSTERED ([BidId] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_CrossRegionBids_Region]
    ON [dbo].[CrossRegionBids]([RegionCode] ASC);

