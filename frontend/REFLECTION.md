# Reflection Frontend

## 1. Did you use any AI tools? If so, which ones and how?

Yes. I built a small agent pipeline where I had specialized AI agents (an Analyzer, Architect, Devil's Advocate, and a TypeScript/React expert) work through the task in sequence. Each agent reviewed the previous one's output. I monitored the whole process and made the final calls on what to keep. My approach is always tempo get a good overview fast, break it into chunks, then fix/implement one by one.

## 2. Were there moments where AI gave you something wrong?

Definitely. A few things I caught:

- The AI initially had a silent catch block in the AddNoteModal it only showed a notification if the error had a `title` property, which meant network errors would be swallowed silently. I caught this when I had the TypeScript expert do a second review pass against AGENTS.md.
- It used `findByText` in tests initially instead of `findByRole`, which goes against the testing query priority in the conventions.
- The form reset was first done in both a `useEffect` and in the cancel handler the useEffect was unnecessary and explicitly forbidden by the conventions.

Having the agents review each other's work twice was key to catching these.

## 3. What was the hardest part?

Keeping track of all the conventions in AGENTS.md and not falling back on patterns from my own projects. Things like always using `queryOptions` helper, never using `useMemo` for simple arrays, and always using Ant Design layout components instead of inline styles these are specific to this team's way of working and easy to miss.

## 4. What would you improve with more time?

- Add more tests especially for the modal form submission flow and error states
- Add pagination and sorting to the table
- Add a loading skeleton instead of the default spinner
- Add an error boundary for the whole feature
- Make the status filter persist in the URL via search params
