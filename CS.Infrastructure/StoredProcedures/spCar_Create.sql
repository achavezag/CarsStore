CREATE OR ALTER PROCEDURE dbo.spCar_Create
    (
    @Id UNIQUEIDENTIFIER,
    @MakeId UNIQUEIDENTIFIER,
    @ModelId UNIQUEIDENTIFIER,
    @Year INT,
    @Color NVARCHAR(50),
    @Mileage INT,
    @Status INT,
    @CreatedMovementId UNIQUEIDENTIFIER,
    @CreatedAt DATETIME2
)
AS
BEGIN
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
    VALUES
        (
            @Id,
            @MakeId,
            @ModelId,
            @Year,
            @Color,
            @Mileage,
            @Status,
            @CreatedMovementId,
            @CreatedAt
    )
END
