// Types for the Maintenance Notes feature.
// Use and extend these as needed in your implementation.

export type NoteStatus = 'open' | 'resolved';

export interface IMaintenanceNote {
  id: string;
  title: string;
  description?: string;
  status: NoteStatus;
  createdAt: string; // ISO 8601 date string
}

export interface ICreateMaintenanceNoteDto {
  title: string;
  description?: string;
  status: NoteStatus;
}
