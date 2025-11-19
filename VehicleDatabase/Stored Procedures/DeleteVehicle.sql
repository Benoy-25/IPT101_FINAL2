CREATE PROCEDURE [dbo].[DeleteVehicle]
	@Id NVARCHAR(50) = null
AS
BEGIN
	DELETE FROM [dbo].[Vehicle] WHERE Id = @Id;
END