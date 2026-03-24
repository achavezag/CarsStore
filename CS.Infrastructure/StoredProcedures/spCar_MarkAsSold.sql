CREATE PROCEDURE spCar_MarkAsSold
    (
    @CarId UNIQUEIDENTIFIER
)
AS
BEGIN
    UPDATE Car
    SET Status = 1
    WHERE Id = @CarId
END
