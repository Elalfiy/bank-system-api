# Bank System API

A small bank wants its customers to open accounts, deposit, withdraw and transfer money, and see every transaction.

**Built with:** ASP.NET Core Web API, EF Core, SQL Server, JWT, Swagger

## How to run

1. Open `BankSystemApi.sln` and run it
2. On the first run it creates the database `BankSystemDb` on `(localdb)\MSSQLLocalDB` and adds the test data
3. Swagger opens on `http://localhost:5080/swagger`

You can also make the tables yourself with `database/create.sql`.

## Test account

| Name | Email | Password | Note |
|---|---|---|---|
| Youssef Elalfy | youssefelalfiy1@gmail.com | 123456 | 2 accounts with money |
| Test Customer | test@bank.com | 123456 | to try the transfer (EG1000000003) |

Call login, copy the token and press **Authorize** in Swagger.

## Endpoints

- POST /api/auth/register, /api/auth/login
- GET /api/accounts, POST /api/accounts
- POST /api/accounts/{id}/deposit, /withdraw, /transfer
- GET /api/accounts/{id}/transactions

The mobile app for this API is [bank-app-flutter](https://github.com/Elalfiy/bank-app-flutter).

The scenario and the rules are in [CASE_STUDY.md](CASE_STUDY.md).
