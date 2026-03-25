# Reflection Backend

## 1. Did you use any AI tools? If so, which ones and how?

Yes. I'm not the strongest in C# so I set up a C# expert agent to first teach me the fundamentals of what the code does, then used my agent pipeline (Analyzer → Architect → C# expert → Devil's Advocate) to work through both the code review and the feature implementation. I stayed in the loop the whole time, reviewing every suggestion before applying it. I used claude-sonnet-4.6.

## 2. Were there moments where AI gave you something wrong?

Several times:

- The AI initially placed `BeginTransaction()` outside the try block, which means if the transaction start itself fails you'd have no error handling. Caught this on the second review pass.
- It generated a regex `"open|resolved"` for status validation, which would match substrings like "unresolved". Had to anchor it to `"^(open|resolved)$"`.
- `CreatedAtAction(nameof(CreateNote), result)` used the wrong overload the second parameter gets interpreted as route values, not the response body. Fixed it to `CreatedAtAction(nameof(CreateNote), null, result)`.
- It threw a plain `Exception` instead of `CreateObjectException` in the first iteration of the handler.

Running the expert review pipeline twice was what caught most of these.

## 3. What was the hardest part?

Remembering the specific conventions from AGENTS.md things like always using policy-based auth with `Permissions` constants instead of role strings, the `m_` prefix for fields, one class per file, and structured logging before and after every operation. It's easy to fall back on patterns from previous projects.

## 4. What would you improve with more time?

- Add unit tests for the command handlers using a mocked repository
- Implement the full CRUD (update, delete endpoints)
- Add request validation middleware instead of relying only on DataAnnotations
- Add a GET by ID endpoint
- Add pagination support to the GetNotes query
