CREATE PROCEDURE [dbo].[GetVehicle]
	@Id NVARCHAR(50) = NULL
AS
BEGIN
	SELECT * FROM [dbo].[Vehicle] AS a WHERE a.[Id] = @Id;
END