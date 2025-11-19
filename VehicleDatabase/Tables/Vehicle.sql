CREATE TABLE [dbo].[Vehicle]
(
	[Id] NVARCHAR(50) NOT NULL PRIMARY KEY, 
    [PlateNumber] NVARCHAR(35) NULL, 
    [OwnerName] NVARCHAR(35) NULL, 
    [OwnerId] NVARCHAR(35) NULL, 
    [Brand] NVARCHAR(35) NULL, 
    [Color] NVARCHAR(35) NULL
)
