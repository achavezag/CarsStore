CREATE OR ALTER PROCEDURE dbo.spMovementDetail_Create
    (
    @Id UNIQUEIDENTIFIER,
    @MovementId UNIQUEIDENTIFIER,
    @CarId UNIQUEIDENTIFIER,
    @UnitPrice DECIMAL(18,2)
)
AS
BEGIN
    INSERT INTO MovementDetail
        (
        Id,
        MovementId,
        CarId,
        UnitPrice
        )
    VALUES
        (
            @Id,
            @MovementId,
            @CarId,
            @UnitPrice
    )
END
