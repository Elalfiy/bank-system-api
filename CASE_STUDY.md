# Case study: Bank System API

Level: Intermediate

## Scenario

A small bank wants its customers to open accounts, deposit, withdraw and transfer money, and see every transaction.

## Rules

- Every customer logs in with JWT and sees only his own accounts
- Amount must be from 1 to 50,000 in one operation
- Can't withdraw or transfer more than the balance
- Transfer saves both accounts together or nothing (database transaction)
- Can't transfer to the same account, max 5 accounts for one customer
- Every operation is saved with the balance after it

## Tables

Customer, Account, BankTransaction

## Tested

25 requests were sent to the running API: right data, wrong data, another customer's account and requests without a token.
