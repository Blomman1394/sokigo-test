import { createBrowserRouter } from 'react-router';
import MaintenanceNoteList  from './feature/MaintenanceNoteList';

export const router = createBrowserRouter([
  {
    path: '/',
    element: <MaintenanceNoteList />,
  },
]);
