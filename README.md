# Banking Transaction System

Name: Abdul Moiz Khan  
Arid No: 2024-Arid-0037  

Desktop banking application made in C# Windows Forms with SQL Server.

## Tools Used
- C# Windows Forms
- Microsoft SQL Server
- ADO.NET

## Database
All tables, sample data, stored procedure, function, and triggers are in `BankingSystemDB.sql`.

### Tables
- Customer
- Customer_Phone
- Account
- Account_Audit_Log
- BankOfficer
- Branch
- Card
- Transaction
- Transaction_Log
- Transfer

### Stored Procedure and Function
- `sp_RegisterCustomer`
- `fn_GetCustomerTotalBalance`

### Triggers
- `trg_Account_ValidateAndAudit` - blocks negative balance and logs balance or status changes in `Account_Audit_Log`
- `trg_Account_PreventDeleteWithBalance` - stops deleting an account if balance is more than 0
- `trg_Transaction_Validate` - checks that transaction amount is greater than 0 and account is Active
- `trg_Transaction_AutoLog` - adds new transactions to `Transaction_Log`
- `trg_Transfer_Validate` - checks transfer amount, blocks transfer to the same account, and checks both accounts are Active

## How to Run
1. Open `BankingSystemDB.sql` in SSMS and execute it.
2. Open the solution file in Visual Studio.
3. Change the server name in `DbHelper.cs` if you are not using `.\SQLEXPRESS`.
4. Run the project.
