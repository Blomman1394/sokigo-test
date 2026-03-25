import { http, HttpResponse } from 'msw';

const notes = [
  { id: '1', title: 'Inspect pump station 3', description: 'Annual pressure check', status: 'open', createdAt: '2025-01-15T08:00:00Z' },
  { id: '2', title: 'Replace valve on line B7', description: null, status: 'resolved', createdAt: '2025-02-20T10:30:00Z' },
  { id: '3', title: 'Check sewer overflow sensor', description: 'Alert triggered twice last week', status: 'open', createdAt: '2025-03-01T14:00:00Z' },
];

let nextId = 4;

export const handlers = [
  http.get('/api/maintenance-notes', ({ request }) => {
    const url = new URL(request.url);
    const status = url.searchParams.get('status');
    const filtered = status && status !== 'all' ? notes.filter(n => n.status === status) : notes;
    return HttpResponse.json(filtered);
  }),

  http.post('/api/maintenance-notes', async ({ request }) => {
    const body = await request.json() as { title: string; description?: string; status: string };
    const note = {
      id: String(nextId++),
      title: body.title,
      description: body.description ?? null,
      status: body.status,
      createdAt: new Date().toISOString(),
    };
    notes.push(note);
    return HttpResponse.json(note, { status: 201 });
  }),

  http.delete('/api/maintenance-notes/:id', ({ params }) => {
    const idx = notes.findIndex(n => n.id === params.id);
    if (idx === -1) return HttpResponse.json({ title: 'Not Found', status: 404 }, { status: 404 });
    notes.splice(idx, 1);
    return new HttpResponse(null, { status: 204 });
  }),
];
