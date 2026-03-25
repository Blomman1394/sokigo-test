# Backend Track — Task Instructions

**Stack:** C#, CQRS via MediatR, Entity Framework Core, Serilog  
**Estimated time:** 2–3 hours  
**Reference:** `AGENTS.md` in this folder — read it before you start

---

## Before You Begin

Read `AGENTS.md` carefully. It describes the architecture patterns and coding conventions our team follows. Your code will be evaluated against these — so will the code in Part 1.

You are encouraged to use AI tools. That said, AI assistants do not always follow team-specific patterns. Part of the test is noticing when they don't.

**You do not need to run anything.** This track is a pure code exercise — no server, no database, no build step required. Just open the files in your editor and start writing. If you want to verify your code compiles, you can optionally run `dotnet build` from this folder, but it is not expected or required.

---

## Part 1 — Code Review (est. 30 min)

The folder `src/code-review/` contains three C# files:

- `CreateNoteHandler.cs` — a MediatR command handler
- `GetNotesHandler.cs` — a MediatR query handler
- `NotesController.cs` — a Web API controller

Each file contains **intentional violations** of our team's conventions from `AGENTS.md`.

**Your task:**

1. Find every violation in all three files.
2. Fix each one directly in the file.
3. For each fix, add a short comment directly above the changed line(s) in the format:

```csharp
// FIX: <brief explanation of what was wrong and why>
```

> **Tip:** There are approximately 8 violations spread across the three files. Some are obvious, some are subtle.

---

## Part 2 — Feature Implementation (est. 1.5–2 hrs)

Implement the backend for a **Create Maintenance Note** feature. This is the kind of feature you would build in our actual product.

Only Planners are allowed to create notes.

The folder `src/feature/` contains starter skeleton files. Use them as your starting point.

### Already provided

The following types are already defined in the project — do not redefine them, just use them:

| Type | Location |
|---|---|
| `IUnitOfWork` | `Shared/IUnitOfWork.cs` |
| `CreateObjectException` (and other exceptions) | `Application/Exceptions/AppExceptions.cs` |
| `MaintenanceNote` entity | `Domain/Entities/MaintenanceNote.cs` |
| `NoteModel` | `Application/MaintenanceNotes/Models/NoteModel.cs` |
| `IMaintenanceNoteRepository` | `Domain/Infrastructure/IMaintenanceNoteRepository.cs` |
| `MediatRController` | `Shared/Controllers/MediatRController.cs` |
| `Permissions` | `Shared/Permissions.cs` |

### What to build

Your task is to implement the four files below. Starter skeletons for the first two are in `src/feature/`.

**1. `CreateNoteDto`** — complete the skeleton in `src/feature/CreateNoteDto.cs`
- Properties: `Title` (string, required), `Description` (string, optional), `Status` (string: `"open"` or `"resolved"`)

**2. `CreateNoteCommand`** — complete the skeleton in `src/feature/CreateNoteCommand.cs`
- A `record` that wraps `CreateNoteDto` and implements `IRequest<NoteModel>`

**3. `CreateNoteCommandHandler`** — create `src/feature/CreateNoteCommandHandler.cs`

**4. `MaintenanceNotesController`** — create `src/feature/MaintenanceNotesController.cs`
- `POST /api/maintenance-notes` endpoint

### Notes

- **No running environment needed.** Write the code as if it will connect to a real database, but nothing needs to execute.
- Focus on correctness of the pattern, not boilerplate project setup.
- Place your implementation files under `src/feature/`.

---

## Part 3 — Reflection (est. 15 min)

Create a file called `REFLECTION.md` in this folder (`backend/`) and answer the following four questions. There are no right or wrong answers — we want to understand how you think.

1. **Did you use any AI tools? If so, which ones and how did they help? If not, why did you choose to work without them?**
2. **If you used AI: were there moments where it gave you something wrong or that didn't match our conventions? How did you notice, and what did you do?**
3. **What was the hardest part of the task and how did you approach it?**
4. **What would you improve or add to the feature given more time?**

Keep answers concise — a few sentences per question is enough.

---

## Submission Checklist

Before submitting, make sure:

- [ ] All violations in Part 1 are fixed and annotated with `// FIX:` comments
- [ ] `CreateNoteCommandHandler` and related files are implemented following all conventions
- [ ] `IUnitOfWork` transaction pattern is used correctly (begin / commit / rollback)
- [ ] Controller uses `[Authorize(Policy = ...)]` and delegates via `Mediator.Send()`
- [ ] `REFLECTION.md` answers all four questions
