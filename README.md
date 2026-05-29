# Currency Exchange Office System

## Course Name
Network Application Development

## Project Title
Currency Exchange Office System

## Author
Newton Muchatuta

## Student ID
68130

---

## Project Description

The Currency Exchange Office System is a network-based application developed using C#, WCF (Windows Communication Foundation), WPF (Windows Presentation Foundation), SQL Server LocalDB, and the NBP API.

The system simulates an online currency exchange office and allows users to:

- Retrieve current exchange rates
- Convert currencies
- Register user accounts
- Add account balances
- Save transaction history

The project follows a client-server architecture where the WPF client communicates with a WCF Web Service, which in turn communicates with the NBP API and SQL Server database.

---

## Technologies Used

- C#
- WCF (Windows Communication Foundation)
- WPF (Windows Presentation Foundation)
- SQL Server LocalDB
- Newtonsoft.Json
- NBP API
- Visual Studio 2022

---

## System Architecture

```text
WPF Client Application
        ↓
WCF Web Service
        ↓
NBP API + SQL Server Database
```

---

## Database Structure

### Users Table

Stores user account information.

| Column | Description |
|----------|-------------|
| UserId | Unique user identifier |
| Username | User login name |
| Password | User password |

### Balances Table

Stores user currency balances.

| Column | Description |
|----------|-------------|
| BalanceId | Unique balance identifier |
| UserId | User reference |
| CurrencyCode | Currency type |
| Amount | Available balance |

### Transactions Table

Stores completed currency conversions.

| Column | Description |
|----------|-------------|
| TransactionId | Unique transaction identifier |
| UserId | User reference |
| FromCurrency | Source currency |
| ToCurrency | Target currency |
| Amount | Original amount |
| ConvertedAmount | Converted amount |
| TransactionDate | Date and time of transaction |

---

## Main Features

### 1. Get Current Exchange Rate

Retrieves real-time exchange rates from the NBP API.

Supported examples:

- USD
- EUR
- GBP
- CHF

---

### 2. Currency Conversion

Converts one currency into another using current exchange rates.

Example:

```text
100 USD → EUR
```

---

### 3. User Registration

Allows new users to be registered and stored in the SQL Server database.

---

### 4. Balance Management

Allows balances to be added for specific users and currencies.

Example:

```text
User ID: 1
Currency: USD
Amount: 1000
```

---

### 5. Transaction History

Automatically stores completed conversions in the database.

Stored information includes:

- User ID
- Source currency
- Target currency
- Original amount
- Converted amount
- Transaction date

---

## WCF Service Methods

### GetCurrentRate()

Returns the current exchange rate for a selected currency.

### ConvertCurrency()

Converts an amount from one currency into another.

### RegisterUser()

Creates a new user account.

### AddBalance()

Stores a balance for a selected user and currency.

### SaveTransaction()

Stores completed transactions in the database.

---

## How To Run The Project

### Step 1

Open the solution in Visual Studio 2022.

### Step 2

Ensure SQL Server LocalDB is installed.

### Step 3

Create the database by running:

```text
database.sql
```

### Step 4

Start the WCF Service project:

```text
CurrencyExchangeService
```

### Step 5

Start the WPF Client project:

```text
CurrencyExchangeClient
```

### Step 6

Use the application to:

- Register users
- Retrieve exchange rates
- Convert currencies
- Add balances
- Save transactions

---

## Repository Structure

```text
CurrencyExchangeOfficeSystem
│
├── CurrencyExchangeClient
├── CurrencyExchangeService
├── Database
│   └── database.sql
│
├── Documentation
│   ├── 1_IExchangeService_Explanation.docx
│   ├── 2_SQL_Database_Explanation.docx
│   ├── 3_MainWindow_Explanation.docx
│   └── 4_ExchangeService_Explanation.docx
│
├── README.md
├── CurrencyExchangeOfficeSystem.sln
├── .gitignore
└── .gitattributes
```

---

## Learning Outcomes

Through this project, the following concepts were demonstrated:

- Network application development
- Client-server communication
- WCF service development
- API integration
- SQL Server database integration
- Desktop application development using WPF
- Data persistence and transaction management

---

## Conclusion

This project demonstrates the development of a distributed network application using WCF, WPF, SQL Server, and external API integration.

The system successfully performs currency exchange operations, stores user and transaction data, retrieves real-time exchange rates from the NBP API, and provides a desktop client interface for interacting with the service.

The project satisfies the requirements of the Network Application Development course and demonstrates practical implementation of service-oriented architecture and database integration.
