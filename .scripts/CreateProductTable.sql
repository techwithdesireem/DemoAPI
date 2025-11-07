CREATE TABLE Products (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(255) NOT NULL,
                    Description NVARCHAR(1000),
                    Price DECIMAL(18,2) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL
                )