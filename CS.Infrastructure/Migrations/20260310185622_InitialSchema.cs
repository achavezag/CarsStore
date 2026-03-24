using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // tablas
            migrationBuilder.Sql(@"
                CREATE TABLE Make
                (
                    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
                    Name NVARCHAR(100) NOT NULL,
                    Country NVARCHAR(100) NOT NULL,
                    Factor DECIMAL(10,2) NOT NULL
                );

                CREATE TABLE Model
                (
                    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
                    MakeId UNIQUEIDENTIFIER NOT NULL,
                    Name NVARCHAR(100) NOT NULL,
                    Factor DECIMAL(10,2) NOT NULL,

                    CONSTRAINT FK_Model_Make
                        FOREIGN KEY (MakeId) REFERENCES Make(Id)
                );

                CREATE TABLE Movement
                (
                    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
                    Type INT NOT NULL,
                    Date DATETIME2 NOT NULL,
                    Total DECIMAL(18,2) NOT NULL,
                    Description NVARCHAR(500),
                    UserId UNIQUEIDENTIFIER NULL,
                    CreatedAt DATETIME2 NOT NULL
                );

                CREATE TABLE Car
                (
                    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
                    MakeId UNIQUEIDENTIFIER NOT NULL,
                    ModelId UNIQUEIDENTIFIER NOT NULL,
                    Year INT NOT NULL,
                    Color NVARCHAR(50) NOT NULL,
                    Mileage INT NOT NULL,
                    Status INT NOT NULL,
                    CreatedMovementId UNIQUEIDENTIFIER NOT NULL,
                    CreatedAt DATETIME2 NOT NULL,

                    CONSTRAINT FK_Car_Make
                        FOREIGN KEY (MakeId) REFERENCES Make(Id),

                    CONSTRAINT FK_Car_Model
                        FOREIGN KEY (ModelId) REFERENCES Model(Id),

                    CONSTRAINT FK_Car_Movement
                        FOREIGN KEY (CreatedMovementId) REFERENCES Movement(Id)
                );

                CREATE TABLE MovementDetail
                (
                    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
                    MovementId UNIQUEIDENTIFIER NOT NULL,
                    CarId UNIQUEIDENTIFIER NOT NULL,
                    UnitPrice DECIMAL(18,2) NOT NULL,

                    CONSTRAINT FK_MovementDetail_Movement
                        FOREIGN KEY (MovementId) REFERENCES Movement(Id),

                    CONSTRAINT FK_MovementDetail_Car
                        FOREIGN KEY (CarId) REFERENCES Car(Id)
                );
            ");

            // table type
            migrationBuilder.Sql(@"
                CREATE TYPE PurchaseCarTableType AS TABLE
                (
                    CarId UNIQUEIDENTIFIER,
                    MakeId UNIQUEIDENTIFIER,
                    ModelId UNIQUEIDENTIFIER,
                    Year INT,
                    Color NVARCHAR(50),
                    Mileage INT,
                    UnitPrice DECIMAL(18,2)
                );
            ");

            var basePath = Path.Combine(AppContext.BaseDirectory, "StoredProcedures");

            foreach (var file in Directory.GetFiles(basePath, "*.sql"))
            {
                var sql = File.ReadAllText(file);
                migrationBuilder.Sql(sql);
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DROP TABLE MovementDetail;
                DROP TABLE Car;
                DROP TABLE Model;
                DROP TABLE Movement;
                DROP TABLE Make;
            ");

            migrationBuilder.Sql(@"DROP TYPE PurchaseCarTableType;");
        }
    }
}
