# Teknisk Lösning — Frontend-uppgift

---

## Del 1 — Code Review fixar

### MaintenanceCard.tsx (5 violations)

**Violation 1 — Rad 31: Non-null assertion (`!`)**
```tsx
// Nuvarande:
const note = data!;

// FIX: Never use non-null assertions — handle undefined explicitly
const note = data;
if (!note) return null;
```
Regel: "Never use non-null assertions (`!`) — always handle null/undefined explicitly"

**Violation 2 — Rad 44–46: Tyst catch-block utan notification**
```tsx
// Nuvarande:
} catch {
  // do nothing
}

// FIX: All try/catch blocks MUST show notification.error() — never silently catch
} catch (error) {
  const err = error as ProblemDetails;
  notification.error({
    message: err.title ?? t('errors.operationFailed'),
    description: err.detail,
  });
}
```
Kräver att `useTranslation` importeras och används. Lägg till:
```tsx
import { useTranslation } from 'react-i18next';
// ...
const [t] = useTranslation();
```
Regel: "All errors MUST use `notification.error()` from `App.useApp()` — never silently catch errors"

**Violation 3 — Rad 50: Hårdkodad sträng "Maintenance Note"**
```tsx
// Nuvarande:
title={<span>Maintenance Note</span>}

// FIX: All user-facing text MUST use useTranslation — never hardcode strings
title={t('notes.maintenanceNote')}
```
Regel: "All user-facing text MUST use `useTranslation` hook — never hardcode strings"

**Violation 4 — Rad 51: Inline style för layout (marginBottom)**
```tsx
// Nuvarande:
style={{ marginBottom: '16px' }}

// FIX: Always use Ant Design layout components — never inline styles for layout/spacing
// Ta bort style-prop. Wrappande komponent ska hantera spacing med Space/Flex.
```
Regel: "Always use Ant Design layout components — never inline styles for layout and spacing"

**Violation 5 — Rad 53: `<div>` med display:flex + gap som inline style**
```tsx
// Nuvarande:
<div style={{ display: 'flex', gap: '8px', alignItems: 'center' }}>

// FIX: Use Ant Design Flex component instead of inline styles for layout
<Flex gap="small" align="center">
```
Importera `Flex` från `antd`.

**Violation 6 — Rad 56–60: `<div>` med onClick + hårdkodad "Delete"**
```tsx
// Nuvarande:
<div onClick={handleDelete} style={{ cursor: 'pointer', color: 'red' }}>
  Delete
</div>

// FIX: Never use div/span with onClick — use Ant Design Button. Also: hardcoded string must use t()
<Button danger type="text" onClick={handleDelete}>
  {t('general.delete')}
</Button>
```
Importera `Button` från `antd`.
Regel: "Never use `<span>` or `<div>` with onClick — always use Ant Design `Button`"
Regel: "All user-facing text MUST use `useTranslation`"

**Sammanfattning MaintenanceCard: 6 violations** (non-null assertion, tyst catch, 2× hårdkodad text, inline layout-styles, div med onClick)

---

### StatusFilter.tsx (3 violations)

**Violation 1 — Rad 20–24: useEffect för att resetta form**
```tsx
// Nuvarande:
useEffect(() => {
  if (!isOpen) {
    form.resetFields();
  }
}, [isOpen, form]);

// FIX: Do NOT use useEffect to reset form state — handle in event handlers directly
// Ta bort hela useEffect-blocket. handleClose hanterar redan form.resetFields().
```
Regel: "Do NOT use useEffect for resetting form state when modal closes — handle in event handlers"

**Violation 2 — Rad 30–36: Onödig useMemo för enkel array**
```tsx
// Nuvarande:
const statusOptions = useMemo(
  () => [
    { value: 'all', label: t('statusFilter.all') },
    ...
  ],
  [t]
);

// FIX: Do NOT use useMemo for simple array/object creation — not an expensive computation
const statusOptions = [
  { value: 'all', label: t('statusFilter.all') },
  { value: 'open', label: t('statusFilter.open') },
  { value: 'resolved', label: t('statusFilter.resolved') },
];
```
Regel: "Do NOT use useMemo for simple array/object creation"

**Violation 3 — Rad 41: autoFocus på Input**
```tsx
// Nuvarande:
<Input autoFocus ...

// FIX: Never use autoFocus on Input components — causes accessibility issues
<Input placeholder={...} onChange={...} />
```
Regel: "Never use `autoFocus` on Input components"

**Violation 4 — Rad 48–52: Deprecated Select.Option**
```tsx
// Nuvarande:
<Select defaultValue={initialStatus} onChange={onStatusChange} style={{ width: 140 }}>
  <Select.Option value="all">...</Select.Option>
  ...
</Select>

// FIX: Use modern options prop instead of deprecated Select.Option
<Select
  defaultValue={initialStatus}
  onChange={onStatusChange}
  style={{ width: 140 }}
  options={statusOptions}
/>
```
Regel: "Always use current, non-deprecated APIs"

**Sammanfattning StatusFilter: 4 violations** (onödig useEffect, onödig useMemo, autoFocus, deprecated Select.Option)

**Totalt: ~10 violations (6 + 4)** — stämmer med "approximately 9" (beroende på om man räknar inline-styles + div-onClick som separata eller kombinerade).

---

## Del 2 — Feature Arkitektur

### Filstruktur

```
src/
├── atoms/
│   └── statusFilterAtom.ts          # NY — Jotai atom
├── feature/
│   ├── types.ts                     # BEFINTLIG — oförändrad
│   ├── MaintenanceNoteList.tsx       # ÄNDRA — huvudkomponent
│   ├── AddNoteModal.tsx              # NY — modal form
│   └── MaintenanceNoteList.test.tsx  # NY — test
├── mocks/
│   └── handlers.ts                  # BEFINTLIG — redan klar med MSW handlers
├── locales/
│   ├── en/Resources.json            # ÄNDRA — lägg till nycklar
│   └── sv/Resources.json            # ÄNDRA — lägg till nycklar
```

### Komponenthierarki & Dataflöde

```
MaintenanceNoteList
├── Flex (layout)
│   ├── <h1>{t('notes.title')}</h1>
│   ├── Select (statusfilter, bunden till Jotai atom)
│   ├── Button "Add note" → öppnar modal
│   └── Table (data från useQuery)
│       └── columns: Title, Status (Tag), Created, Actions
└── AddNoteModal
    └── Modal + Form (Title, Description, Status)
```

**Dataflöde:**
1. `statusFilterAtom` → `useAtom` i MaintenanceNoteList → skickas till `queryOptions`
2. `useQuery(notesQueryOptions(status))` → hämtar data → matar Table
3. AddNoteModal: `useMutation` → POST → `onSuccess` → invalidateQueries + stäng modal

### Jotai Atom Design

```typescript
// src/atoms/statusFilterAtom.ts
import { atom } from 'jotai';
import type { NoteStatus } from '../feature/types';

type StatusFilter = NoteStatus | 'all';

export const statusFilterAtom = atom<StatusFilter>('all');
```

Minimal — en enda atom. Typen utökar `NoteStatus` med `'all'`.

### React Query — queryOptions + mutation

```typescript
// Inuti MaintenanceNoteList.tsx (eller separat fil om man vill)

const notesQueryOptions = (status: string) =>
  queryOptions({
    queryKey: ['maintenance-notes', status],
    queryFn: async () => {
      const res = await fetch(`/api/maintenance-notes?status=${status}`);
      return res.json() as Promise<IMaintenanceNote[]>;
    },
  });

// Mutation i AddNoteModal:
const createNoteMutation = useMutation({
  mutationFn: async (dto: ICreateMaintenanceNoteDto) => {
    const res = await fetch('/api/maintenance-notes', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(dto),
    });
    if (!res.ok) throw await res.json();
    return res.json() as Promise<IMaintenanceNote>;
  },
  onSuccess: () => {
    queryClient.invalidateQueries({ queryKey: ['maintenance-notes'] });
  },
});
```

### Modal Form Design

```typescript
// AddNoteModal.tsx
interface IAddNoteModalProps {
  open: boolean;
  onClose: () => void;
}
```

**Form fields:**
- `title` — Input, required (`rules: [{ required: true }]`)
- `description` — Input.TextArea, optional
- `status` — Select med `options` prop, default `'open'`

**Submit-flöde:**
1. `async handleSubmit` → `form.validateFields()` i try/catch
2. `await createNoteMutation.mutateAsync(values)`
3. `form.resetFields()` + `onClose()`
4. catch → `notification.error()`

**Cancel-flöde:**
1. `form.resetFields()` + `onClose()`

Ingen useEffect för reset — allt i event handlers.

### Translations

**en/Resources.json — lägg till:**
```json
{
  "notes": {
    "title": "Maintenance Notes",
    "addNote": "Add note",
    "columns": {
      "title": "Title",
      "status": "Status",
      "createdAt": "Created",
      "actions": "Actions"
    },
    "form": {
      "titleLabel": "Title",
      "titleRequired": "Title is required",
      "description": "Description",
      "status": "Status"
    },
    "status": {
      "open": "Open",
      "resolved": "Resolved"
    },
    "errors": {
      "createFailed": "Failed to create note"
    }
  },
  "statusFilter": {
    "all": "All"
  }
}
```

**sv/Resources.json — lägg till:**
```json
{
  "notes": {
    "title": "Underhållsanteckningar",
    "addNote": "Lägg till anteckning",
    "columns": {
      "title": "Titel",
      "status": "Status",
      "createdAt": "Skapad",
      "actions": "Åtgärder"
    },
    "form": {
      "titleLabel": "Titel",
      "titleRequired": "Titel krävs",
      "description": "Beskrivning",
      "status": "Status"
    },
    "status": {
      "open": "Öppen",
      "resolved": "Löst"
    },
    "errors": {
      "createFailed": "Kunde inte skapa anteckning"
    }
  },
  "statusFilter": {
    "all": "Alla"
  }
}
```

### Test-strategi

**En testfil:** `MaintenanceNoteList.test.tsx`

**Test 1 (obligatoriskt):** Verifiera att tabellen renderar en antecknings titel efter data laddats.
```typescript
test('renders note title in table', async () => {
  render(
    <ProvidersForTests>
      <MaintenanceNoteList />
    </ProvidersForTests>
  );
  expect(await screen.findByText('Inspect pump station 3')).toBeInTheDocument();
});
```

Använder `findByText` (async) eftersom data laddas via React Query + MSW.
MSW handlers redan konfigurerade i `src/mocks/handlers.ts`, setup i `src/testing/setup.ts`.

---

## Del 3 — Implementation Plan

### Steg-för-steg ordning

1. **Fixa MaintenanceCard.tsx** — alla 6 violations med FIX-kommentarer
2. **Fixa StatusFilter.tsx** — alla 4 violations med FIX-kommentarer
3. **Skapa `src/atoms/statusFilterAtom.ts`** — Jotai atom
4. **Uppdatera translations** — en/Resources.json + sv/Resources.json
5. **Implementera `AddNoteModal.tsx`** — modal med form + mutation
6. **Implementera `MaintenanceNoteList.tsx`** — tabell, filter, query, knapp
7. **Skapa `MaintenanceNoteList.test.tsx`** — minst ett test
8. **Kör `npm run typecheck` + `npm run test`** — verifiera
9. **Skriv `REFLECTION.md`**

### Designprinciper

- **KISS**: Minimal kod, inga onödiga abstraktioner
- **Allt i feature-mappen**: queryOptions definieras i MaintenanceNoteList.tsx, inte i separat fil
- **Ingen onödig memoization**: inga useMemo/useCallback
- **Inga useEffects**: all state-hantering i event handlers
- **Ant Design layout**: Flex/Space istället för inline styles
- **Strikt i18n**: alla strängar via `t()`
- **Strikt felhantering**: alla catch-block visar notification.error()
