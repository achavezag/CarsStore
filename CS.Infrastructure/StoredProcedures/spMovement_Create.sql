CREATE OR ALTER PROCEDURE dbo.spMovement_Create
    (
    @Id UNIQUEIDENTIFIER,
    @Type INT,
    @Date DATETIME2,
    @Total DECIMAL(18,2),
    @Description NVARCHAR(500),
    @CreatedAt DATETIME2
)
AS
BEGIN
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
            @Id,
            @Type,
            @Date,
            @Total,
            @Description,
            @CreatedAt
    )
END
