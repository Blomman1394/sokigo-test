import { atom } from 'jotai';
import type { NoteStatus } from '../feature/types';

export type StatusFilter = 'all' | NoteStatus;

export const statusFilterAtom = atom<StatusFilter>('all');
