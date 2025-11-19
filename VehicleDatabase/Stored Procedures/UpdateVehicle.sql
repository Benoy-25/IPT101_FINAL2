CREATE PROCEDURE [dbo].[UpdateVehicle]
	@Id NVARCHAR(40) = NULL, 
    @PlateNumber NVARCHAR(35) = NULL,
	@OwnerName NVARCHAR(35) = NULL,
	@OwnerId NVARCHAR(35) = NULL,
	@Brand NVARCHAR(35) = NULL,
	@Color NVARCHAR(35) = NULL
AS
BEGIN
UPDATE [dbo].[Vehicle]
	SET [PlateNumber] = @PlateNumber,
		[OwnerName] = @OwnerName,
		[OwnerId] = @OwnerId,
		[Brand] = @Brand,
		[Color] = @Color
	WHERE [Id] = @Id;
END