import { useMutation, useQuery, queryOptions } from '@tanstack/react-query';
// FIX: Added Button and Flex — need Button for clickable elements, Flex for layout
import { App, Button, Card, Flex, Tag } from 'antd';
// FIX: Was missing useTranslation — all visible text needs i18n
import { useTranslation } from 'react-i18next';
import type { ProblemDetails } from '../types/api';
// FIX: Reusing the shared type from feature/types instead of duplicating it here
import type { IMaintenanceNote } from '../feature/types';

interface IMaintenanceCardProps {
  noteId: string;
  onDeleted: () => void;
}

const noteQueryOptions = (id: string) =>
  queryOptions({
    queryKey: ['maintenance-notes', id],
    queryFn: async () => {
      const res = await fetch(`/api/maintenance-notes/${id}`);
      // FIX: Missing res.ok check — non-ok responses need to throw so React Query treats them as errors
      if (!res.ok) throw await res.json();
      return res.json() as Promise<IMaintenanceNote>;
    },
  });

export const MaintenanceCard = ({ noteId, onDeleted }: IMaintenanceCardProps) => {
  const [t] = useTranslation();
  const { notification } = App.useApp();
  const { data } = useQuery(noteQueryOptions(noteId));

  // FIX: Removed non-null assertion (data!) — need to handle undefined explicitly
  if (!data) return null;

  const deleteMutation = useMutation({
    mutationFn: async () => {
      const res = await fetch(`/api/maintenance-notes/${noteId}`, { method: 'DELETE' });
      if (!res.ok) throw await res.json();
    },
    onSuccess: onDeleted,
  });

  const handleDelete = async () => {
    try {
      await deleteMutation.mutateAsync();
    } catch (error) {
      // FIX: Empty catch block — need to show error notification to the user
      const err = error as ProblemDetails;
      notification.error({
        message: err.title ?? t('errors.operationFailed'),
        description: err.detail,
      });
    }
  };

  return (
    // FIX: Replaced inline marginBottom style — also changed hardcoded title to use t()
    <Card title={t('notes.maintenanceNote')}>
      {/* FIX: Ersatte div med inline flex-styles med Ant Design Flex-komponent */}
      <Flex gap="small" align="center">
        <span>{data.title}</span>
        <Tag color={data.status === 'open' ? 'orange' : 'green'}>{data.status}</Tag>
        {/* FIX: Ersatte div onClick med Ant Design Button — div/span med onClick är förbjudet */}
        <Button danger type="text" onClick={handleDelete}>
          {t('general.delete')}
        </Button>
      </Flex>
    </Card>
  );
};
