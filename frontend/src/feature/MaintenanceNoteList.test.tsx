import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { ProvidersForTests } from '../testing/ProvidersForTests';
import MaintenanceNoteList from './MaintenanceNoteList';

describe('MaintenanceNoteList', () => {
  it('renders the heading', async () => {
    render(
      <ProvidersForTests>
        <MaintenanceNoteList />
      </ProvidersForTests>,
    );
    const heading = await screen.findByRole('heading', { name: /maintenance notes/i });
    expect(heading).toBeInTheDocument();
  });

  it('renders note titles from API', async () => {
    render(
      <ProvidersForTests>
        <MaintenanceNoteList />
      </ProvidersForTests>,
    );
    const cell = await screen.findByRole('cell', { name: /inspect pump station 3/i });
    expect(cell).toBeInTheDocument();
  });

  it('renders the add note button', async () => {
    render(
      <ProvidersForTests>
        <MaintenanceNoteList />
      </ProvidersForTests>,
    );
    const button = await screen.findByRole('button', { name: /add note/i });
    expect(button).toBeInTheDocument();
  });
});
