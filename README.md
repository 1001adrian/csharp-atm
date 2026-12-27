# C# Console Banking / ATM Simulator

[![CI](https://github.com/1001adrian/csharp-atm/actions/workflows/ci.yml/badge.svg)](https://github.com/1001adrian/csharp-atm/actions/workflows/ci.yml)

> **About this project:** This is a teaching/study project created in December
> 2026 as portfolio material. It is based on topics commonly taught in
> Brazilian programming courses and on subjects I teach (web programming, REST
> APIs, relational databases and C# for beginners). It is not production
> software, has no clients, and was not developed over months. The evolution
> described below — Object Calisthenics first, then Domain-Driven Design with
> real robustness rules — also happened in December 2026, as study exercises.

## What it does

A console ATM over a single demo account (holder "Ana", account `1001`,
opening balance 500, demo PIN `1234` — teaching credentials only, hard-coded
in the composition root, `Program.cs`):

- PIN authentication with at most 3 failed attempts, then the account locks
- Deposit, withdrawal, balance inquiry and statement from a menu
- Statement/history: opening balance, deposits and withdrawals, each entry
  with date/time, signed amount and the resulting balance
- Withdrawal limits: at most 1,000 per operation and 2,000 per calendar day
- Complete input validation: empty, non-numeric, zero, negative and
  more-than-two-decimal-place amounts are rejected with consistent
  `Error: ...` messages, and a rejected operation never changes the balance
  or the history
- Money is `decimal`, never `double`; amounts are parsed and formatted in the
  current culture (so `250.50` in en-US, `250,50` in pt-BR)

## How to run

```bash
dotnet run   # requires the .NET SDK; demo account 1001, PIN 1234
dotnet test csharp-atm.Tests/csharp-atm.Tests.csproj   # xUnit test suite
```

> **Compilation note (honest):** this code was written and evolved in
> December 2026 on a machine with no .NET SDK and no other C# compiler
> (`dotnet`, `mcs`, `csc` and `mono` were all verified absent), so it was
> originally only manually reviewed, never compiled locally. That gap is
> now closed by continuous integration: every push to `main` builds the
> project and runs the xUnit suite in `csharp-atm.Tests/` on GitHub Actions
> (see the CI badge above and `.github/workflows/ci.yml`). The tests cover
> the core scenarios documented below — deposits, withdrawals, insufficient
> funds, the 1,000-per-operation and 2,000-per-day limits (including the
> calendar-day boundary), PIN lockout after 3 failed attempts, statement
> rendering, input validation and the repository/application-service
> behavior. It remains a December 2026 study project, not production
> software.

### Example session

Currency formatting follows the machine culture; this example assumes en-US.
Timestamps come from the injected clock (the system clock at runtime).

```text
Account number: 1001
PIN: 1234
Authentication successful.
1) Deposit  2) Withdraw  3) Balance  4) Statement  5) Exit
Choose: 1
Amount: 250.50
Deposit completed.
Ana (account 1001) - balance: $750.50
1) Deposit  2) Withdraw  3) Balance  4) Statement  5) Exit
Choose: 2
Amount: 100
Withdrawal completed.
Ana (account 1001) - balance: $650.50
1) Deposit  2) Withdraw  3) Balance  4) Statement  5) Exit
Choose: 4
Ana (account 1001) - balance: $650.50
2026-12-27 11:45:00  OpeningBalance  $500.00  balance: $500.00
2026-12-27 11:45:20  Deposit  +$250.50  balance: $750.50
2026-12-27 11:45:35  Withdrawal  -$100.00  balance: $650.50
1) Deposit  2) Withdraw  3) Balance  4) Statement  5) Exit
Choose: 5
Goodbye.
```

Errors look like this (the session continues after menu/amount errors; a
locked account ends the session):

```text
Account number: 1001
PIN: 0000
Error: Invalid PIN. 2 attempt(s) remaining.
PIN: 1234
Authentication successful.
1) Deposit  2) Withdraw  3) Balance  4) Statement  5) Exit
Choose: 2
Amount: abc
Error: Invalid amount.
1) Deposit  2) Withdraw  3) Balance  4) Statement  5) Exit
Choose: 2
Amount: 1500
Error: Withdrawal exceeds the per-operation limit of $1,000.00.
```

## Domain-Driven Design

### Bounded context

There is exactly one bounded context: **ATM Banking** — one holder operating
one account through an ATM session: authenticate with a PIN, deposit,
withdraw within limits, and read the balance and statement. Words like
"account", "holder", "PIN" and "statement" mean exactly what the glossary
below says, everywhere in the code.

Explicitly outside the context (not modeled, on purpose): transfers between
accounts, cards and card networks, fees, interest, multiple currencies,
account opening/closing workflows, unlocking a locked account (a bank
back-office concern — the error message says to contact the bank), real
persistence, networking and real credential security (the demo PIN is stored
as a plain value object for teaching; a real system would store a salted
hash outside the domain model). Persistence is an in-memory adapter, so
restarting the program reseeds the demo account and resets the lock — a
documented limitation of the teaching setup, not domain behavior.

### Ubiquitous language

| Term | Meaning in this context |
| --- | --- |
| Account holder | The person who owns the account (`AccountHolder`). |
| Account number | The identity of an account; digits only (`AccountNumber`). |
| Bank account | The aggregate: balance, history, limits and PIN state for one account number (`BankAccount`). |
| Money | An amount in the single implicit currency, two decimal places (`Money`). |
| PIN | The 4-digit secret the holder types to authenticate (`PersonalIdentificationNumber`). |
| Authentication | Checking a candidate PIN; 3 failures lock the account (`PinAuthentication`). |
| Locked account | State after 3 failed PIN attempts; even the correct PIN is rejected. |
| Deposit | Adding a positive amount to the balance. |
| Withdrawal | Removing a positive amount, subject to limits and available funds. |
| Per-operation limit | Maximum amount of a single withdrawal (demo: 1,000). |
| Daily limit | Maximum total withdrawn per calendar day (demo: 2,000). |
| Transaction record | One immutable history entry: type, signed amount, resulting balance, timestamp. |
| Statement | The account header plus every transaction record in order. |
| Balance inquiry | Reading the current balance; it is not a transaction and adds no history entry. |

### Building blocks

- **Aggregate root — `BankAccount`.** The only entry point for changing
  account state. It protects the invariants in one place, tell-don't-ask
  style (no getters; behavior is `Deposit`, `Withdraw`, `Authenticate`,
  `DescribeBalance`, `DescribeStatement`):
  - opening balance is never negative, and is recorded as the first entry;
  - deposits and withdrawals are strictly positive;
  - a withdrawal never exceeds the per-operation limit, the daily limit
    (summed from today's records) or the balance — checked in that order;
  - balance and history change together: every accepted operation appends
    exactly one record with the resulting balance; a rejected operation
    changes neither;
  - PIN failures accumulate inside the aggregate and lock it at 3.
- **Entities.** `BankAccount` (identity: its `AccountNumber`;
  `HasNumber`/`IsSameAccountAs` express identity without exposing state) and
  `PinAuthentication` (stateful, inside the aggregate). `TransactionRecord`
  is an immutable entry owned by the aggregate's history.
- **Value objects** (immutable, equality by value where it matters):
  `Money`, `AccountHolder`, `AccountNumber`, `PersonalIdentificationNumber`
  (never exposes the code; it only answers `Matches(candidate)`), and
  `WithdrawalLimits` — a small domain policy that knows how to judge a
  withdrawal against both limits.
- **First-class collection — `TransactionHistory`** owns the record list,
  sums today's withdrawals and renders the statement body; nobody else
  touches the list.
- **Repository (port + adapter).** The domain declares
  `BankAccountRepository` (`FindByNumber`, `Save`); infrastructure provides
  `InMemoryBankAccountRepository`. The domain never knows how accounts are
  stored, and `Save` replaces any previous version of the same account
  identity. An unknown number fails with the deliberately generic
  "Invalid account number or PIN.", so login does not reveal whether an
  account exists.
- **Application service — `BankingApplicationService`** orchestrates each use
  case (find aggregate → tell it what happened → save) and owns no business
  rules. Notably, authentication saves in a `finally` block, so a failed PIN
  attempt is persisted too — with a real repository, that is what makes the
  lock survive restarts. It also parses the amount text into `Money` and
  stamps operations from the clock.
- **Injectable clock (port + adapter).** The application layer declares
  `Clock`; infrastructure provides `SystemClock`. Domain methods receive the
  timestamp as a parameter, so tests can substitute a fixed clock and assert
  exact statement timestamps and daily-limit day boundaries.
- **Presentation** (`AutomatedTellerMachine`, `LoginPrompt`,
  `TransactionProcessor`, `MenuChoice`, `MenuOptions`) only does console I/O
  and translates exceptions into consistent `Error: <message>` lines. The
  domain contains no `Console` calls; it returns descriptions
  (`DescribeBalance`/`DescribeStatement`) for the presentation to print.
- **Composition root — `Program`** wires repository, clock, application
  service and ATM, and seeds the demo account. It is the only place that
  knows every layer.

```text
Domain/          BankAccount (aggregate root), Money, AccountHolder,
                 AccountNumber, PersonalIdentificationNumber, PinAuthentication,
                 WithdrawalLimits, TransactionHistory, TransactionRecord,
                 TransactionType, BankAccountRepository (port)
Application/     BankingApplicationService, Clock (port)
Infrastructure/  InMemoryBankAccountRepository, SystemClock (adapters)
Presentation/    AutomatedTellerMachine, LoginPrompt, TransactionProcessor,
                 MenuChoice, MenuOptions
Program.cs       composition root + demo seed
```

Dependencies point inward: presentation → application → domain;
infrastructure implements ports declared by domain/application.

## Object Calisthenics, merged with DDD

The code contains **no comments**; names carry the explanation. The nine
rules are kept wherever they do not fight the domain model:

1. **One level of indentation per method** — guard clauses and small
   extracted methods (`RunOnce`, `TryOnce`, `Dispatch`, `ReportError`)
   instead of nested blocks.
2. **No `else`** — early returns and separate `if` checks throughout.
3. **Wrap primitives and strings** — `Money`, `AccountHolder`,
   `AccountNumber`, `PersonalIdentificationNumber` and `MenuChoice` wrap the
   raw values; validation lives in their constructors/factory.
4. **First-class collections** — `TransactionHistory` owns the records,
   `MenuOptions` owns the menu entries, the repository owns its account list.
5. **One dot per line** — no chained calls; intermediate values get named
   variables. (Qualified names such as `TransactionType.Deposit` or
   `CultureInfo.CurrentCulture` are names, not navigation.)
6. **Do not abbreviate** — `AutomatedTellerMachine`,
   `PersonalIdentificationNumber`, `BankingApplicationService`, `exception`,
   `amountText`, and other full names throughout.
7. **Classes under 50 lines** — mostly kept (14 of 20 files are 7–45 lines).
   Relaxed where DDD asks for a coordinator or a rich aggregate, counting
   blank lines, `using`s and namespace: `BankAccount` (68, aggregate root
   with its invariants), `LoginPrompt` (70) and `TransactionProcessor` (73,
   presentation coordinators), `BankingApplicationService` (55, one method
   per use case), `TransactionRecord` (56) and
   `InMemoryBankAccountRepository` (51). Splitting these further would
   scatter one use case or one invariant across classes just to hit a number.
8. **At most two instance variables per class** — kept except where the
   domain model needs cohesion: the aggregate root `BankAccount` holds six
   (number, holder, history, limits, PIN authentication, balance) because
   those invariants must change atomically; the immutable
   `TransactionRecord` holds four (type, amount, balance after, timestamp);
   the presentation coordinator `AutomatedTellerMachine` holds three
   collaborators. Hiding state inside artificial wrapper objects to satisfy
   the count would make the model less honest, not better.
9. **No getters, setters, or public properties** — tell, don't ask:
   `BankAccount.DescribeStatement`, `PinAuthentication.Authenticate`,
   `WithdrawalLimits.EnsureWithdrawalAllowed`, `Money.Parse`/`Plus`/`Minus`
   and `ToString` on value objects replace property access. The only queries
   are behavior-shaped (`IsLocked`, `HasNumber`, `DescribeBalance`), never
   raw state exposure.

## Test scenarios

These scenarios document the expected behavior. The core ones (deposits,
withdrawals, insufficient funds, both withdrawal limits and the day
boundary, PIN lockout, statement, validation, repository and
application-service behavior) are automated as xUnit tests in
`csharp-atm.Tests/` and run in CI on every push; the console-session ones
(menu choices, EOF handling) remain documented scenarios. Unless stated
otherwise, setup is the demo seed: account
`1001`, PIN `1234`, opening balance 500, limits 1,000/operation and
2,000/day. "History unchanged" means no new record and the same balance.

### Authentication

| # | Scenario | Expected result |
| --- | --- | --- |
| 1 | Correct account and PIN | "Authentication successful.", menu appears. |
| 2 | Wrong PIN once, then correct PIN | "Error: Invalid PIN. 2 attempt(s) remaining.", then success; the failure count resets. |
| 3 | Wrong PIN three times | Third failure: "Error: Account is locked after too many failed PIN attempts.", then "Session ended." |
| 4 | Correct PIN after lock (domain level: `Authenticate` on the locked aggregate) | Rejected with "Account is locked. Contact the bank to unlock it." The console ends the session at lock time, so there is no fourth prompt; restarting reseeds the in-memory demo (documented limitation). |
| 5 | Unknown account number (e.g. `9999`), any PIN, three attempts | Each attempt: generic "Error: Invalid account number or PIN." (does not reveal the account does not exist), then "Session ended." |
| 6 | Account number with letters, or empty | "Error: Account number must contain digits only." / "Error: Account number is required.", then "Session ended." without a PIN prompt. |
| 7 | PIN with wrong length or letters as candidate | Counts as a failed attempt ("Invalid PIN. N attempt(s) remaining."); the stored PIN format is validated at construction (exactly 4 digits). |

### Deposits and withdrawals

| # | Scenario | Expected result |
| --- | --- | --- |
| 8 | Deposit 250.50 | "Deposit completed.", balance 750.50, one `Deposit +250.50` record with resulting balance 750.50. |
| 9 | Deposit 0, -10, `abc`, empty, or `10.999` | Respectively "Deposit must be positive." (twice), "Invalid amount." (twice), "Amount must have at most two decimal places." Balance and history unchanged. |
| 10 | Withdraw 100 | "Withdrawal completed.", balance 400, one `Withdrawal -100` record. |
| 11 | Withdraw 600 (within limits, above balance) | "Error: Insufficient funds." Balance and history unchanged. |
| 12 | Withdraw 1,000.01 | "Error: Withdrawal exceeds the per-operation limit of 1,000." — limit is checked before funds, so this wins even though the balance is also insufficient. |
| 13 | Deposit 2,000 (balance 2,500); withdraw 1,000; withdraw 1,000; withdraw 0.01 | First two succeed (daily total reaches exactly 2,000); third: "Error: Withdrawal exceeds the daily limit of 2,000." |
| 14 | Same as 13, but the clock is advanced to the next calendar day before the last withdrawal | The 0.01 withdrawal succeeds: the daily total only sums records from the timestamp's calendar day. Needs a fixed/test `Clock`. |
| 15 | Withdraw 0 or -50 | "Error: Withdrawal must be positive." Balance and history unchanged. |
| 16 | Amount beyond `decimal` range, or with a currency symbol | "Error: Invalid amount." (parse failure), nothing changes. |

### Statement, balance and menu

| # | Scenario | Expected result |
| --- | --- | --- |
| 17 | Statement right after login | Header plus exactly one `OpeningBalance` record with the seed timestamp and balance 500. |
| 18 | Deposit, withdrawal, balance inquiry, then statement | Records in chronological order with signed amounts and resulting balances; the balance inquiry adds no record. |
| 19 | Fixed clock returning a known instant for every operation | Every record shows that exact `yyyy-MM-dd HH:mm:ss` timestamp, proving time is injected, not read inside the domain. |
| 20 | Menu choice `9`, `abc`, or empty | "Error: Invalid option. Choose a number from 1 to 5." and the menu repeats. |
| 21 | End-of-input (EOF) at the menu | Program exits silently instead of looping forever. EOF at the amount prompt is "Invalid amount." and returns to the menu; EOF at the PIN prompt counts as a failed attempt, so login still terminates. |
| 22 | Menu choice with surrounding spaces, e.g. ` 3 ` | Accepted as Balance (input is trimmed). |

### Domain and infrastructure units

| # | Scenario | Expected result |
| --- | --- | --- |
| 23 | Construct account with negative opening balance; holder with blank name; limits with daily below per-operation, or non-positive | `ArgumentException` with the specific message; no object is created. |
| 24 | `Money` value equality: parse `10.50` twice | The two instances are `Equals` with the same hash code; `Plus`/`Minus` return new instances and never mutate. |
| 25 | Repository: save an account, save a new instance with the same number, then `FindByNumber` | Returns the latest saved instance (replace by identity, no duplicates). Unknown number throws the generic login error. |
| 26 | Failed PIN attempt through the application service with a recording repository double | `Save` is still called (the `finally` block), so the incremented failure count would persist with a real repository. |

## Evolution (December 2026, honestly)

1. Initial teaching version: menu loop over an account with holder "Ana" and
   balance 500.
2. Object Calisthenics refactor: nine rules applied, same behavior.
3. DDD structure (bounded context, ubiquitous language, aggregate with
   protected invariants, value objects, repository and clock ports with
   in-memory/system adapters, application service) merged with the
   calisthenics, plus statement/history, withdrawal limits, PIN lockout
   and complete input validation.
4. Automated tests and CI: an xUnit suite in `csharp-atm.Tests/` covering
   the core scenarios above, built and run on GitHub Actions on every push
   to `main` — which is also where the code is compiled, since the
   development machine has no .NET SDK (see the compilation note).

All of it is study/portfolio work from December 2026 — no clients, no
production use.
