CREATE PROCEDURE [dbo].[CreateVehicle]
	@Id NVARCHAR(50) = NULL, 
    @PlateNumber NVARCHAR(35) = NULL,
	@OwnerName NVARCHAR(35) = NULL,
	@OwnerId NVARCHAR(35) = NULL,
	@Brand NVARCHAR(35) = NULL,
	@Color NVARCHAR(35) = NULL
AS
BEGIN
INSERT INTO [dbo].[Vehicle] ([PlateNumber],[OwnerName],[OwnerId],[Brand],[Color])
	VALUES (@PlateNumber, @OwnerName, @OwnerId, @Brand, @Color);
END