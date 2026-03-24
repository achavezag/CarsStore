CREATE PROCEDURE spPurchase_Create
    (
    @MovementId UNIQUEIDENTIFIER,
    @Date DATETIME2,
    @Description NVARCHAR(500),
    @CreatedAt DATETIME2,
    @Cars PurchaseCarTableType READONLY
)
AS
BEGIN

    DECLARE @Total DECIMAL(18,2)
    DECLARE @PurchaseType INT = 0

    SELECT @Total = SUM(UnitPrice)
    FROM @Cars

    INSERT INTO Movement
        (
        Id,
        Type,
        Date,
        Total,
        Description,
        CreatedAt
        )
    VALUES
        (
            @MovementId,
            @PurchaseType,
            @Date,
            @Total,
            @Description,
            @CreatedAt
)

    INSERT INTO Car
        (
        Id,
        MakeId,
        ModelId,
        Year,
        Color,
        Mileage,
        Status,
        CreatedMovementId,
        CreatedAt
        )
    SELECT
        CarId,
        MakeId,
        ModelId,
        Year,
        Color,
        Mileage,
        0,
        @MovementId,
        @CreatedAt
    FROM @Cars

    INSERT INTO MovementDetail
        (
        Id,
        MovementId,
        CarId,
        UnitPrice
        )
    SELECT
        NEWID(),
        @MovementId,
        CarId,
        UnitPrice
    FROM @Cars

END