# Project guidance

## Approval and scope

- Do not change project files unless the user has explicitly approved the specific change.
- Treat a clear request to implement a change as approval for that requested scope only. Ask before making additional or unrelated changes.
- If approval is ambiguous, explain the proposed change and ask before editing.
- Do not run database-changing commands or apply migrations without explicit approval.

## Project structure

- This repository uses .NET 11 and C# with nullable reference types and implicit usings enabled.
- `Ironman.slnx` contains the `IronmanApp`, `Ironmanclasslib`, and `UnitTests` projects.
- `IronmanApp` is an ASP.NET Core Razor Pages application. Keep page handling and UI work in its existing Razor Pages, shared UI, and service structure.
- `Ironmanclasslib` contains shared models, interfaces, repositories, and services.
- EF Core Power Tools generates database-first models in `Ironmanclasslib/Models`. Treat generated files as generated output; make schema changes in the database or SQL scripts, then regenerate the models rather than hand-editing generated files.
- Database setup scripts are in `initDB`. Keep SQL schema changes consistent with the generated models and the existing database relationships.
- `UnitTests` uses xUnit.

## Implementation style

- Follow the existing framework, project structure, naming, and patterns. Deviate only when there is a strong reason, and explain it.
- Prefer simple, explicit, readable C# over compressed or clever syntax.
- Use descriptive names and explicit types where they improve clarity. Prefer clear block-bodied control flow over overly compact forms.
- Lambda expressions are allowed when they make the code clear.
- Do not add application-authored JavaScript. Existing framework- or package-provided JavaScript assets (such as Bootstrap behavior and client-side validation) may be referenced as needed; implement app-specific behavior with Razor, C#, and CSS instead.
- Keep changes focused on the user's request. Do not fix unrelated issues.
- Use the existing dependency and configuration patterns. Do not put credentials or connection strings in source code.

## Build and tests

- Build the solution with `dotnet build Ironman.slnx`.
- Run tests with `dotnet test Ironman.slnx`.
- Prefer the smallest relevant build or test command that validates a change.
- Do not change dependencies, frameworks, or project configuration unless the task requires it and the user approves it.
