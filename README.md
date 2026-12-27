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
## How to run
```bash
dotnet run   # requires the .NET SDK
```
> Note: written in December 2026 on a machine without the .NET SDK, so this
> code was not compiled here. It uses only basic C# and should compile as-is
> with a current SDK; please report any issue.
## Architecture decisions
- `BankAccount` holds the rules (no negative balance); `Program` only does I/O.
- Money uses `decimal`, never `double` — a deliberate teaching point.
