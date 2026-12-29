# CSE 210 — Programming with Classes (C# / .NET)

A collection of C# object-oriented programming projects completed for **CSE 210** at BYU–Idaho, covering encapsulation, abstraction, inheritance, and polymorphism.

## Projects

| Week | Project | Concepts |
| :--- | :--- | :--- |
| Week 01 | `Exercise1`–`Exercise5` | C# fundamentals, conditionals, loops, lists, functions |
| Week 02 | `Journal`, `Resumes` | Classes, object composition, file I/O persistence |
| Week 03 | `Fractions`, `ScriptureMemorizer` | Encapsulation, constructors, getters/setters |
| Week 04 | `OnlineOrdering`, `YouTubeVideos` | Abstraction, multi-class domain modeling |
| Week 05 | `Homework`, `Mindfulness` | Inheritance, protected members, console UX |
| Week 06 | `Shapes`, `EternalQuest` | Polymorphism, abstract classes, goal tracking |
| Week 07 | `ExerciseTracking` | Polymorphic summaries across `Running`, `Cycling`, `Swimming` |

## Build & Run

Requires **.NET SDK 10.0+**:

```bash
dotnet build cse210-ww-student-template.sln
dotnet run --project week06/EternalQuest/EternalQuest.csproj
```

## Fixes & Cleanup

- Fixed `Fraction.GetTop()` returning `_bottom`, added `GetBottom()`, renamed `setBottom` → `SetBottom`, and guarded against zero denominators (`week03/Fractions`).
- Fixed `ChecklistGoal.RecordEvent()` so completion bonus is awarded only once when reaching the target (`week06/EternalQuest`).
- Added safe `int.TryParse` input validation and empty-state checks in `GoalManager.cs`.
- Hardened `Journal.Save()` / `Load()` with ISO-8601 timestamps, `DateTime.TryParse`, and pipe-delimiter handling (`week02/Journal`).
- Standardized C# filenames in `week04/` to PascalCase and removed stray screenshot files.
