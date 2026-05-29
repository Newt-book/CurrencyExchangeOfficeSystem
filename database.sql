CREATE TABLE Users
(
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL,
    Password NVARCHAR(50) NOT NULL
);

CREATE TABLE Balances
(
    BalanceId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT,
    CurrencyCode NVARCHAR(10),
    Amount FLOAT,

    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE TABLE Transactions
(
    TransactionId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT,
    FromCurrency NVARCHAR(10),
    ToCurrency NVARCHAR(10),
    Amount FLOAT,
    ConvertedAmount FLOAT,
    TransactionDate DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);