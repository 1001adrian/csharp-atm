# 🏦 C# ATM Simulator — Domain-Driven Design + Object Calisthenics, Zero Comments, Tested in CI

[![CI](https://github.com/1001adrian/csharp-atm/actions/workflows/ci.yml/badge.svg)](https://github.com/1001adrian/csharp-atm/actions/workflows/ci.yml)
![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit-69_tests-5C2D91)
![DDD](https://img.shields.io/badge/Architecture-Domain--Driven_Design-0A66C2)
![Object Calisthenics](https://img.shields.io/badge/Style-Object_Calisthenics-E34F26)
![Comments](https://img.shields.io/badge/Comments-zero-success)

**A console ATM built the way production code should be built** — a rich
domain aggregate protecting its own invariants, value objects instead of
primitives, ports and adapters, an injectable clock, and a test suite that
runs on every push. Small scope, serious engineering: this is the project
where I practice — and teach — the design disciplines that keep banking
rules correct.

> **About this project (honest, up front):** teaching/study project created
> in **December 2026** as portfolio material, based on topics from Brazilian
> programming courses and subjects I teach (web programming, REST APIs,
> relational databases, C# for beginners). Not production software, no
> clients, not developed over months. The evolution below — Object
> Calisthenics first, then Domain-Driven Design with real robustness rules,
> then automated tests + CI — all happened in December 2026 as study
> exercises. Small and recent, and deliberately engineered well beyond what
> its size requires.

## ✨ Highlights

| | |
| --- | --- |
| 🧠 **Rich domain model** | `BankAccount` aggregate root guards every invariant: positive amounts, per-operation and daily withdrawal limits, PIN lockout, balance/history atomicity. No anemic entities, no getters. |
| 🧱 **Value objects everywhere** | `Money` (decimal, never double), `AccountNumber`, `AccountHolder`, `PersonalIdentificationNumber`, `WithdrawalLimits` — invalid states are unrepresentable. |
| 🔌 **Ports & adapters** | Domain declares `BankAccountRepository`; application declares `Clock`. Infrastructure plugs in `InMemoryBankAccountRepository` and `SystemClock`. Swap in a database without touching a rule. |
| 🚫💬 **Zero comments** | The entire codebase — tests included — contains not a single comment. Names carry the explanation; if code needs a comment, it gets renamed or refactored. |
| 🧪 **69 automated tests** | xUnit suite covering deposits, withdrawals, insufficient funds, both limits (including the calendar-day boundary), PIN lockout after 3 failures, statement rendering, validation, culture-aware money parsing (pt-BR and en-US, ambiguous separators rejected), service behavior and the login prompt (failed logins look identical for known and unknown accounts). |
| 🤖 **CI on every push** | GitHub Actions builds the app and runs the full suite on `ubuntu-latest` with .NET 8 — see the badge above. |
| 🕐 **Time is injected** | Domain methods receive timestamps; tests substitute a fixed clock and assert exact statement times and day boundaries. No hidden `DateTime.Now` in the domain. |
| 🛡️ **Security-minded details** | Every failed login prints the same generic "Invalid account number or PIN." with the attempts remaining, whether the account exists, the PIN is wrong or the account just locked (login never reveals whether an account exists — pinned by a test comparing both outputs); failed PIN attempts are persisted via `Save` in a `finally` block, so lockout would survive restarts with a real repository. |

## 🏗️ Architecture

Dependencies point inward. The domain knows nothing about consoles, clocks
or storage; presentation only does I/O; `Program.cs` is the single
composition root that knows every layer.

```mermaid
flowchart TB
    subgraph Presentation["🖥️ Presentation — console I/O only"]
        ATM[AutomatedTellerMachine]
        Login[LoginPrompt]
        Processor[TransactionProcessor]
        Menu[MenuChoice / MenuOptions]
    end
    subgraph Application["⚙️ Application — use-case orchestration, no rules"]
        Service[BankingApplicationService]
        ClockPort{{"Clock (port)"}}
    end
    subgraph Domain["🧠 Domain — the rules live here"]
        Account[BankAccount<br/>aggregate root]
        Values[Money · AccountNumber · AccountHolder<br/>PersonalIdentificationNumber · WithdrawalLimits]
        History[TransactionHistory / TransactionRecord]
        Auth[PinAuthentication]
        RepoPort{{"BankAccountRepository (port)"}}
    end
    subgraph Infrastructure["🔌 Infrastructure — adapters"]
        Repo[InMemoryBankAccountRepository]
        SysClock[SystemClock]
    end
    Program[Program.cs<br/>composition root + demo seed]
    Presentation --> Application
    Application --> Domain
    Repo -. implements .-> RepoPort
    SysClock -. implements .-> ClockPort
    Program --> Presentation
    Program --> Infrastructure
```

## What it does

A console ATM over a single demo account (holder "Ana", account `1001`,
opening balance 500, demo PIN `1234` — teaching credentials only, hard-coded
in the composition root, `Program.cs`):

- 🔐 PIN authentication with at most 3 failed attempts, then the account locks
- 💵 Deposit, withdrawal, balance inquiry and statement from a menu
- 🧾 Statement/history: opening balance, deposits and withdrawals, each entry
  with date/time, signed amount and the resulting balance
- 🚧 Withdrawal limits: at most 1,000 per operation and 2,000 per calendar day
- ✅ Complete input validation: empty, non-numeric, zero, negative and
  more-than-two-decimal-place amounts are rejected with consistent
  `Error: ...` messages, and a rejected operation never changes the balance
  or the history
- 🪙 Money is `decimal`, never `double`; amounts are parsed and formatted in
  the current culture (so `250.50` in en-US, `250,50` in pt-BR), and
  thousands separators are rejected instead of guessed — typing `10.50` in
  pt-BR or `10,50` in en-US is an error, never a silent 1050

## ▶️ How to run

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/1001adrian/csharp-atm.git
cd csharp-atm
dotnet run                                          # demo account 1001, PIN 1234
dotnet test csharp-atm.Tests/csharp-atm.Tests.csproj  # 69 xUnit tests
```

## 🎯 Design decisions

1. **The aggregate is the only door.** Every state change goes through
   `BankAccount` (`Deposit`, `Withdraw`, `Authenticate`), so invariants —
   limits, funds, lockout, balance/history consistency — are enforced in
   exactly one place, tell-don't-ask style.
2. **Check order is a business rule.** Withdrawals validate positivity →
   per-operation limit → daily limit → funds, in that order, and the tests
   pin that order down (withdrawing 1,000.01 from a 500 balance reports the
   limit, not insufficient funds).
3. **Rejected operations change nothing.** Balance and history move together
   or not at all; tests assert the statement is byte-identical after a
   rejection.
4. **Failed logins are state too.** Authentication saves in a `finally`
   block, so the failure counter persists even when authentication throws —
   verified by a recording-repository test double.
5. **No primitive obsession.** Amounts, account numbers, holders and PINs
   are types with validation in their constructors; the PIN object never
   exposes its code, it only answers `Matches(candidate)`.
6. **Object Calisthenics as a forcing function.** One indentation level, no
   `else`, first-class collections, no abbreviations, no getters — kept
   wherever they don't fight the domain model, with the deliberate
   exceptions documented below.
7. **Tests read like the spec.** Test names are sentences
   (`DailyLimitOnlySumsWithdrawalsFromTheSameCalendarDay`), no comments,
   one behavior per test, culture pinned explicitly (en-US by default; the
   money-parsing tests also pin pt-BR) so money formatting and parsing
   assertions are deterministic anywhere.

## ⚠️ Honest limitations

- **Study project, December 2026.** One bounded context, one demo account,
  no clients, no production use — the depth is in the design, not the scope.
- **In-memory persistence.** Restarting reseeds the demo account and resets
  the PIN lock. The repository port is exactly where a real database
  adapter would go.
- **Demo credentials.** The PIN is a plain value object for teaching; a
  real system would store a salted hash outside the domain model. No
  transfers, fees, interest, cards or multi-currency — explicitly out of
  the bounded context (see below).
- **Built and tested in CI on every push.** GitHub Actions compiles the
  project and runs all 69 tests on every push to `main`
  (`.github/workflows/ci.yml`), and the badge at the top shows the current
  status. Building locally requires the .NET 8 SDK (see "How to run").
- **Console-session scenarios** (menu choices, EOF handling) are documented
  in the scenario tables below; the domain/application scenarios and the
  login prompt are the automated ones.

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
Error: Invalid account number or PIN. 2 attempt(s) remaining.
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
  "Invalid account number or PIN.", and the login prompt maps every
  authentication failure to that same message, so login does not reveal
  whether an account exists.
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
7. **Classes under 50 lines** — mostly kept (13 of 20 files are 7–45 lines).
   Relaxed where DDD asks for a coordinator or a rich aggregate, counting
   blank lines, `using`s and namespace: `BankAccount` (68, aggregate root
   with its invariants), `LoginPrompt` (79) and `TransactionProcessor` (73,
   presentation coordinators), `BankingApplicationService` (55, one method
   per use case), `TransactionRecord` (56) and
   `InMemoryBankAccountRepository` (51) and `Money` (54, parsing,
   two-decimal invariant and overflow handling). Splitting these further would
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
boundary, PIN lockout, statement, validation, culture-aware money parsing,
repository and application-service behavior, plus the login prompt) are
automated as xUnit tests in `csharp-atm.Tests/` and run in CI on every
push; the remaining console-session ones (menu choices, EOF handling)
remain documented scenarios. Unless stated
otherwise, setup is the demo seed: account
`1001`, PIN `1234`, opening balance 500, limits 1,000/operation and
2,000/day. "History unchanged" means no new record and the same balance.

### Authentication

| # | Scenario | Expected result |
| --- | --- | --- |
| 1 | Correct account and PIN | "Authentication successful.", menu appears. |
| 2 | Wrong PIN once, then correct PIN | "Error: Invalid account number or PIN. 2 attempt(s) remaining.", then success; the failure count resets. |
| 3 | Wrong PIN three times | Third failure prints the same generic "Error: Invalid account number or PIN." (the lock is not announced, so it cannot confirm the account exists), then "Session ended." The aggregate is locked from then on. |
| 4 | Correct PIN after lock (domain level: `Authenticate` on the locked aggregate) | Rejected with "Account is locked. Contact the bank to unlock it." The console ends the session at lock time, so there is no fourth prompt; restarting reseeds the in-memory demo (documented limitation). |
| 5 | Unknown account number (e.g. `9999`), any PIN, three attempts | Byte-identical output to a known account with a wrong PIN (scenarios 2–3): generic "Error: Invalid account number or PIN." with attempts remaining, then "Session ended." An automated test compares both outputs. |
| 6 | Account number with letters, or empty | "Error: Account number must contain digits only." / "Error: Account number is required.", then "Session ended." without a PIN prompt. |
| 7 | PIN with wrong length or letters as candidate | Counts as a failed attempt (generic message with attempts remaining); the stored PIN format is validated at construction (exactly 4 ASCII digits). |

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
| 27 | `Money.Parse` under pt-BR and en-US: `10,50` (pt-BR) and `10.50` (en-US) vs. `10.50` (pt-BR), `10,50` (en-US), `1.000,00` (pt-BR), `1,000.00` (en-US) | The culture's own decimal separator parses to 10.50; the other culture's separator and any thousands separator are rejected with "Invalid amount." instead of silently becoming 1050 or 1000. |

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
   to `main`.
5. Security audit (2026-12-31): failed logins made indistinguishable for
   known and unknown accounts, ASCII-only digits in account number and
   PIN, holder names reject terminal control/bidi characters, `Money`
   enforces two decimal places and reports overflow as a domain error,
   Dependabot (NuGet, Actions) and a read-only CI token.

All of it is study/portfolio work from December 2026 — no clients, no
production use.
