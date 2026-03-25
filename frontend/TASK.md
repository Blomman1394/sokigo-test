# Frontend Track — Task Instructions

**Stack:** React 19, TypeScript (strict), Vite, Ant Design 6, Jotai, TanStack React Query, React Router 7, i18next  
**Estimated time:** 2–3 hours  
**Reference:** `AGENTS.md` in this folder — read it before you start

---

## Before You Begin

Read `AGENTS.md` carefully. It describes the coding conventions our team follows. Your code will be evaluated against these rules — so will the code in Part 1.

You are encouraged to use AI tools. That said, AI assistants do not always follow team-specific conventions. Part of the test is noticing when they don't.

---

## Part 1 — Code Review (est. 30 min)

The folder `src/code-review/` contains two React components: `MaintenanceCard.tsx` and `StatusFilter.tsx`.

Both files contain **intentional violations** of our team's coding conventions from `AGENTS.md`.

**Your task:**

1. Find every violation in both files.
2. Fix each one directly in the file.
3. For each fix, add a short comment directly above the changed line(s) in the format:

```tsx
// FIX: <brief explanation of what was wrong and why>
```

> **Tip:** There are approximately 9 violations spread across the two files. Some are obvious, some are subtle.

---

## Part 2 — Feature Implementation (est. 1.5–2 hrs)

Build a **Maintenance Notes** feature. This is the kind of feature you would build in our actual product.

The folder `src/feature/` contains starter files with types and a component skeleton. Use them as your starting point.

### What to build

A `MaintenanceNoteList` page component that:

**Data & State**
- Fetches a list of maintenance notes from `GET /api/maintenance-notes` using TanStack React Query
- Uses the `queryOptions` helper pattern (see `AGENTS.md`)
- Has a status filter (`"all" | "open" | "resolved"`) stored in a Jotai atom
- The query re-fetches when the filter changes

**UI**
- Displays notes in an Ant Design `Table`
- Table columns: Title, Status (tag), Created date, Actions
- An "Add note" button that opens a modal form
- The modal form has: Title (required), Description (optional), Status (Select)
- On submit: calls `POST /api/maintenance-notes` as a mutation, closes modal on success, invalidates the query

**You do not need a real API.** Mock the responses however you prefer (a local array, MSW, or just a `Promise.resolve()`). What matters is the code structure, not a running server.

### Tests

Write **at least one Vitest test** for your implementation. The test must use `@testing-library/react`. Wrap with `ProvidersForTests` if needed.

Suggested test: verify the table renders a note's title after data loads.

Place test files with a `.test.tsx` suffix next to the component they test.

### Translation files

Both locale files already exist with base keys. Add your feature-specific translation keys to each:

- `src/locales/en/Resources.json`
- `src/locales/sv/Resources.json`

---

## Part 3 — Reflection (est. 15 min)

Create a file called `REFLECTION.md` in this folder (`frontend/`) and answer the following four questions. There are no right or wrong answers — we want to understand how you think.

1. **Did you use any AI tools? If so, which ones and how did they help? If not, why did you choose to work without them?**
2. **If you used AI: were there moments where it gave you something wrong or that didn't match our conventions? How did you notice, and what did you do?**
3. **What was the hardest part of the task and how did you approach it?**
4. **What would you improve or add to the feature given more time?**

Keep answers concise — a few sentences per question is enough.

---

## Submission Checklist

Before submitting, make sure:

- [ ] All violations in Part 1 are fixed and annotated with `// FIX:` comments
- [ ] `MaintenanceNoteList` (or equivalent) is implemented following all conventions
- [ ] Translation keys exist in both `en/Resources.json` and `sv/Resources.json`
- [ ] At least one test exists and passes
- [ ] `REFLECTION.md` answers all four questions
