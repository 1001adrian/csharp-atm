# C# Console Banking / ATM Simulator
> **About this project:** This is a teaching/study project created in December 2026
> as portfolio material. It is based on topics commonly taught in Brazilian
> programming courses and on subjects I teach (web programming, REST APIs,
> relational databases and C# for beginners). It is not production software,
> has no clients, and was not developed over months.

## What it demonstrates
- Object-oriented programming for beginners: classes, encapsulation, methods
- Input validation and a menu loop in a console app
- The same kind of exercise I use when instructing beginners in C#
- A console menu (Deposit / Withdraw / Exit) over an account that starts
  with a balance of 500 for the holder "Ana"

## Object Calisthenics refactor (December 2026)
In December 2026 this teaching project was refactored to follow the nine
Object Calisthenics rules, keeping the same console behavior:

1. **One level of indentation per method** — guard clauses and small
   extracted methods (`RunOnce`, `Process`, `Apply`, `ReportError`) instead
   of nested blocks.
2. **No `else`** — early returns and separate `if` checks in
   `MenuChoice.ApplyTo`.
3. **Wrap primitives and strings** — `Money` wraps the `decimal` amount,
   `AccountHolder` wraps the holder name, and `MenuChoice` wraps the raw
   menu input.
4. **First-class collections** — `MenuOptions` owns the menu entries array
   and knows how to print itself; no other class touches the collection.
5. **One dot per line** — no chained calls; intermediate values get their
   own named variable (periods inside message strings aside).
6. **Do not abbreviate** — `AutomatedTellerMachine`, `TransactionProcessor`,
   `exception`, `amountText`, and other full names throughout.
7. **Classes under 50 lines** — one class per file, each file between
   11 and 47 lines.
8. **At most two instance variables per class** — `BankAccount` holds only
   its holder and balance; `AutomatedTellerMachine` holds only its menu
   options and transaction processor; the rest hold one.
9. **No getters, setters, or public properties** — tell, don't ask:
   `BankAccount.PrintStatement`, `MenuChoice.ApplyTo`, and `ToString` on the
   value objects replace the old `Holder`/`Balance` properties.

The code also contains no comments; names carry the explanation.

## How to run
```bash
dotnet run   # requires the .NET SDK
```
> Note: written and refactored in December 2026 on a machine without the
> .NET SDK (verified: `dotnet` is not installed there), so this code was
> not compiled. It went through a manual syntax review instead — balanced
> braces, one class per file, basic C# only — and should compile as-is
> with a current SDK; please report any issue.

## Architecture decisions
- `BankAccount` holds the rules (no negative opening balance, positive
  deposits/withdrawals, no overdraft); the console classes only do I/O.
- Money uses `decimal`, never `double` — a deliberate teaching point, now
  encapsulated in the `Money` value object, which also parses user input
  and formats itself as currency.
