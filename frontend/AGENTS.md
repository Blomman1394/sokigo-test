# AGENTS.md - Frontend Technical Reference

Essential coding conventions for this project. Read this before starting any task.

## Quick Reference — Mandatory Rules

- ⚠️ **All user-facing text MUST use `useTranslation` hook** — never hardcode strings
- ⚠️ **All translations MUST be added to both `src/locales/en/Resources.json` and `src/locales/sv/Resources.json`**
- ⚠️ **All errors MUST use `notification.error()` from `App.useApp()`** — never silently catch errors
- ⚠️ **Never use non-null assertions (`!`)** — always handle null/undefined explicitly
- ⚠️ **Never use `<span>` or `<div>` with onClick** — always use Ant Design `Button`
- ⚠️ **Never use `autoFocus` on Input components** — causes accessibility issues
- ⚠️ **Always use Ant Design layout components** (`Row`, `Col`, `Flex`, `Space`) — never inline styles for layout

---

## Technologies

**Core:** React `^19.2.4`, TypeScript `^5.6.2` (strict mode), Vite `^6.3.2`
**UI:** Ant Design `6.3.1`, styled-components `^6.1.13`
**State:** Jotai `^2.18.0` (client state), TanStack React Query `^5.55.4` (server state)
**Routing:** React Router `^7.13.1` — import from `react-router`
**i18n:** i18next `23.15.1`, react-i18next `^14.1.3`
**Testing:** Vitest `^3.1.2`, @testing-library/react `^16.0.1`, MSW `^2.4.4`

---

## TypeScript

**Strict mode enabled** — all strict type checking options active.

- Never use non-null assertions (`!`)
- Always handle `null`/`undefined` explicitly
- Use optional chaining (`?.`) and nullish coalescing (`??`)

```typescript
// ❌ BAD
const item = data?.find(x => x.id === id)!;

// ✅ GOOD
const item = data?.find(x => x.id === id);
if (!item) return;
```

---

## React Patterns

**Functional components only** — no class components.
**No React import needed** — uses `react-jsx` transform.
**Props typed with interfaces** — use `I` prefix (e.g., `IComponentProps`).
**Prefer primitive props** — use primitive types over objects/arrays when possible.

```typescript
// ❌ BAD
interface ItemsTableProps {
  sorting?: { field: keyof Item; order: 'ascend' | 'descend' };
}

// ✅ GOOD
interface IItemsTableProps {
  sortField?: keyof Item;
  sortOrder?: 'ascend' | 'descend';
}
```

### useMemo and useCallback

**Only use for:**
- Expensive computations (large array transformations, complex calculations)
- Referential equality needed (props to memoized components)

**Do NOT use for:**
- Simple array/object creation
- Basic transformations
- Column definitions
- Event handlers (unless passed to memoized components)

```typescript
// ❌ BAD — unnecessary memoization
const columns = useMemo(() => [{ title: 'Name', dataIndex: 'name' }], []);

// ✅ GOOD
const columns = [{ title: 'Name', dataIndex: 'name' }];
```

### useEffect

**Use for:** Synchronizing with external systems (subscriptions, timers, third-party libraries)

**Do NOT use for:**
- Resetting form state when modal closes (handle in event handlers)
- Responding to user actions (use event handlers directly)
- Deriving state from props (use prop directly)

```typescript
// ❌ BAD — redundant useEffect
useEffect(() => {
  if (!open) form.resetFields();
}, [open, form]);

const handleCancel = () => {
  form.resetFields();
  onCancel();
};

// ✅ GOOD — handle in event handlers only
const handleCancel = () => {
  form.resetFields();
  onCancel();
};
```

### Async/Await

Always prefer `async/await` over promise chains.

```typescript
// ❌ BAD
form.validateFields().then(values => mutation.mutate(values));

// ✅ GOOD
const handleSubmit = async () => {
  try {
    const values = await form.validateFields();
    mutation.mutate(values);
  } catch {
    // Ant Design Form handles validation errors automatically
  }
};
```

### Deprecated APIs

Always use current, non-deprecated APIs. Check library documentation before using any API.

```typescript
// ❌ BAD — deprecated Select.Option
<Select>
  <Select.Option value="active">Active</Select.Option>
</Select>

// ✅ GOOD — modern options prop
<Select options={[{ value: 'active', label: 'Active' }]} />
```

---

## File Organization

**Naming:**
- Components: PascalCase (`MaintenanceNoteList.tsx`)
- Hooks: camelCase with `use` prefix (`useNotes.ts`)
- Utilities: camelCase (`apiHelpers.ts`)
- Interfaces: PascalCase with `I` prefix (`IMaintenanceNoteListProps`)
- Tests: `.test.tsx` suffix

**Import Order** (enforced by ESLint):
1. External dependencies
2. Relative imports

```typescript
import { Button, Space } from 'antd';
import { useTranslation } from 'react-i18next';
import { useNotes } from '../../hooks/useNotes';
```

---

## Styling & Layout

**⚠️ MANDATORY: Always use Ant Design layout components** (`Row`, `Col`, `Flex`, `Space`) for positioning and spacing. **Never use inline styles for layout and spacing.**

```typescript
// ❌ BAD
<div style={{ padding: '20px', display: 'flex', gap: '16px' }}>
  <Button>Cancel</Button>
</div>

// ✅ GOOD
<Flex gap="middle" style={{ padding: '20px' }}>
  <Button>Cancel</Button>
</Flex>
```

**⚠️ MANDATORY: Never use `<span>` or `<div>` with onClick.**

```typescript
// ❌ BAD
<span onClick={() => handleEdit(record)} style={{ cursor: 'pointer' }}>{text}</span>

// ✅ GOOD
<Button type="text" onClick={() => handleEdit(record)}>{text}</Button>
```

**⚠️ MANDATORY: Never use `autoFocus` on Input components.**

---

## State Management

**Jotai** — use for client state (UI state, preferences, filters)
**TanStack React Query** — use for server state (API data, caching)

### Jotai

Create atoms in `src/atoms/`:

```typescript
import { atom, useAtom } from 'jotai';

const statusFilterAtom = atom<'all' | 'open' | 'resolved'>('all');
```

### TanStack React Query

**Always use `queryOptions` helper** for type safety and reusability:

```typescript
import { useQuery, queryOptions } from '@tanstack/react-query';

const notesQueryOptions = (status: string) => queryOptions({
  queryKey: ['notes', status],
  queryFn: async () => {
    const res = await fetch(`/api/maintenance-notes?status=${status}`);
    return res.json() as Promise<IMaintenanceNote[]>;
  },
});
```

---

## React Router

In v7, import directly from `react-router` (not `react-router-dom`):

```typescript
import { createBrowserRouter, RouterProvider, useLoaderData } from 'react-router';
```

Use `loader` functions for data loading. Access data with `useLoaderData`:

```typescript
export const route = {
  path: '/notes/:noteId',
  element: <NoteDetail />,
  loader: async ({ params }) => {
    const note = await fetchNote(params.noteId);
    return { note };
  },
};
```

---

## Internationalization (i18next)

**⚠️ CRITICAL: All user-facing text MUST use `useTranslation` hook.** Never hardcode strings.

- `src/locales/en/Resources.json` (English)
- `src/locales/sv/Resources.json` (Swedish)

```typescript
import { useTranslation } from 'react-i18next';

export const MyComponent = () => {
  const [t] = useTranslation();
  return <Button>{t('general.cancel')}</Button>;
};
```

**Translation key structure:**

```json
{
  "general": { "cancel": "Cancel", "save": "Save" },
  "notes": { "title": "Maintenance Notes", "addNote": "Add note" }
}
```

**Adding translations:**
1. Add to both `src/locales/en/Resources.json` and `src/locales/sv/Resources.json`
2. Use dot notation: `t('notes.addNote')`
3. Group by feature (e.g., `notes.*`, `statusFilter.*`)

---

## Error Handling

**⚠️ CRITICAL: All try/catch blocks MUST show an error notification. DO NOT silently catch errors.**

Use Ant Design's `App.useApp()` hook, which provides `notification` (and `message`, `modal`).
Your component tree must be wrapped in `<App>` for this to work — see `src/main.tsx`.

```typescript
import { App } from 'antd';
import { useTranslation } from 'react-i18next';
import type { ProblemDetails } from '../types/api';

const MyComponent = () => {
  const [t] = useTranslation();
  const { notification } = App.useApp();

  const handleAction = async () => {
    try {
      await mutation.mutateAsync(data);
    } catch (error) {
      const err = error as ProblemDetails;
      notification.error({
        message: err.title ?? t('errors.operationFailed'),
        description: err.detail,
      });
    }
  };
};
```

**`ProblemDetails` type** (RFC 7807 — standard API error shape, defined in `src/types/api.ts`):

```typescript
export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
}
```

**Note:** Validation errors from `form.validateFields()` are handled by Ant Design Form automatically. Only show notifications for API/mutation errors.

---

## Testing

**Framework:** Vitest with @testing-library/react

**Query Priority:**
1. `getByRole` / `findByRole` (most accessible)
2. `getByLabelText` / `findByLabelText` (form inputs)
3. `getByText` / `findByText` (visible text)
4. `getByTestId` / `findByTestId` (last resort)

**Always wrap with `ProvidersForTests`** when using React Router, React Query, or Jotai atoms:

```typescript
import { render, screen } from '@testing-library/react';
import { ProvidersForTests } from '../../testing/ProvidersForTests';

test('should render notes', async () => {
  render(
    <ProvidersForTests>
      <MaintenanceNoteList />
    </ProvidersForTests>
  );
  const heading = await screen.findByRole('heading', { name: /maintenance notes/i });
  expect(heading).toBeInTheDocument();
});
```

**MSW:** API calls are mocked automatically via handlers in `src/mocks/handlers.ts`.

---

## Code Quality

**Commands:**
- `npm run dev` — start dev server
- `npm run lint` — lint and auto-fix
- `npm run typecheck` — type check only
- `npm run test` — run tests
- `npm run build` — production build

---

## AI Agent Guidelines

1. **TypeScript:** Never use `!` assertions, always handle null/undefined explicitly
2. **React:** Functional components only, hooks at top level, pure components
3. **i18n:** ⚠️ **MANDATORY** — all user-facing text uses `useTranslation`, add to both language files
4. **Styling:** Always use Ant Design layout components, never inline styles for layout
5. **State:** Jotai for client state, React Query for server state
6. **Errors:** ⚠️ **MANDATORY** — always use `notification.error()` from `App.useApp()` in try/catch
7. **Testing:** Use `ProvidersForTests`, prefer `getByRole` queries
8. **Code Quality:** Run `npm run lint` and `npm run typecheck` before completing

### Example Component Pattern

```typescript
import { App, Button, Space, Table } from 'antd';
import { useTranslation } from 'react-i18next';
import { useQuery, useMutation, useQueryClient, queryOptions } from '@tanstack/react-query';
import type { ProblemDetails } from '../types/api';

const notesQueryOptions = queryOptions({
  queryKey: ['notes'],
  queryFn: async () => {
    const res = await fetch('/api/maintenance-notes');
    return res.json() as Promise<IMaintenanceNote[]>;
  },
});

interface IMaintenanceNote {
  id: string;
  title: string;
  status: 'open' | 'resolved';
}

export const NoteList = () => {
  const [t] = useTranslation();
  const { notification } = App.useApp();
  const queryClient = useQueryClient();
  const { data, isLoading } = useQuery(notesQueryOptions);

  const deleteMutation = useMutation({
    mutationFn: (id: string) => fetch(`/api/maintenance-notes/${id}`, { method: 'DELETE' }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['notes'] }),
  });

  const handleDelete = async (id: string) => {
    try {
      await deleteMutation.mutateAsync(id);
    } catch (error) {
      const err = error as ProblemDetails;
      notification.error({
        message: err.title ?? t('notes.errors.deleteFailed'),
        description: err.detail,
      });
    }
  };

  const columns = [
    { title: t('notes.columns.title'), dataIndex: 'title' },
    {
      title: t('notes.columns.actions'),
      render: (_: unknown, record: IMaintenanceNote) => (
        <Button danger type="text" onClick={() => handleDelete(record.id)}>
          {t('general.delete')}
        </Button>
      ),
    },
  ];

  return <Table loading={isLoading} dataSource={data} columns={columns} rowKey="id" />;
};
```
