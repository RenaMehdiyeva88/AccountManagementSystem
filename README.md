# AccountManagementSystem

A C# (.NET 10) console application for basic bank account management. It supports creating accounts, viewing account details and balance, and depositing or withdrawing money. Each account is stored as a plain text file, with deposits and withdrawals appended as transaction lines. Includes a custom exception type for handling duplicate account numbers.

## Features

- Create a new account with a randomly generated account number
- View an account's details and current balance (calculated from its transaction history)
- Deposit money into an account
- Withdraw money from an account (with insufficient balance protection)
- Custom exception (`AccountException`) for duplicate account number handling
- File-based storage: each account is a separate `.txt` file

## Technologies

- C#
- .NET 10.0
- Console application
- File-based data storage
- Custom exception handling

## Requirements

- .NET SDK 10.0 or higher installed (https://dotnet.microsoft.com/download)
- Important: the app currently reads and writes account files from a hardcoded folder path, `C:\PB501Files\Accounts`. You'll need to create this folder on your machine (or update the path in `Program.cs`) before running the app, especially if you're not on Windows.

## Installation and Run

git clone https://github.com/RenaMehdiyeva88/AccountManagementSystem.git
cd AccountManagementSystem

# Create the accounts folder the app expects (Windows example):
mkdir C:\PB501Files\Accounts

dotnet run

## Usage Example

After running the program, a menu will appear:

1. Create Account
2. View Account
3. Deposit Money
4. Withdraw Money
5. Exit
Enter your choice:

Choose an option by entering the corresponding number and follow the on-screen instructions.

## Project Structure

AccountManagementSystem/
├── Program.cs                    # Entry point: menu, account creation, deposits, withdrawals
├── AccountException.cs           # Custom exception for duplicate account numbers
├── AccountManagementSystem.csproj
└── README.md

## Author

RenaMehdiyeva88 (https://github.com/RenaMehdiyeva88)
