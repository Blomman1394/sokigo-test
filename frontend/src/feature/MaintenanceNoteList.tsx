import { App, Button, Flex, Table, Tag } from 'antd';
import { useTranslation } from 'react-i18next';
import { useQuery, useMutation, useQueryClient, queryOptions } from '@tanstack/react-query';
import { useAtom } from 'jotai';
import { useState } from 'react';
import type { IMaintenanceNote } from './types';
import type { ProblemDetails } from '../types/api';
import { statusFilterAtom } from '../atoms/statusFilterAtom';
import type { StatusFilter } from '../atoms/statusFilterAtom';
import { AddNoteModal } from './AddNoteModal';

const notesQueryOptions = (status: StatusFilter) =>
  queryOptions({
    queryKey: ['maintenance-notes', status],
    queryFn: async () => {
      const res = await fetch(`/api/maintenance-notes?status=${status}`);
      if (!res.ok) throw await res.json();
      return res.json() as Promise<IMaintenanceNote[]>;
    },
  });

const MaintenanceNoteList = () => {
  const [t] = useTranslation();
  const { notification } = App.useApp();
  const queryClient = useQueryClient();
  const [status, setStatus] = useAtom(statusFilterAtom);
  const [modalOpen, setModalOpen] = useState(false);
  const { data, isLoading } = useQuery(notesQueryOptions(status));

  const deleteMutation = useMutation({
    mutationFn: async (id: string) => {
      const res = await fetch(`/api/maintenance-notes/${id}`, { method: 'DELETE' });
      if (!res.ok) throw await res.json();
    },
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['maintenance-notes'] }),
  });

  const handleDelete = async (id: string) => {
    try {
      await deleteMutation.mutateAsync(id);
    } catch (error) {
      const err = error as ProblemDetails;
      notification.error({
        message: err.title ?? t('errors.operationFailed'),
        description: err.detail,
      });
    }
  };

  const statusFilterOptions = [
    { value: 'all', label: t('notes.filterAll') },
    { value: 'open', label: t('notes.filterOpen') },
    { value: 'resolved', label: t('notes.filterResolved') },
  ];

  const columns = [
    { title: t('notes.columnTitle'), dataIndex: 'title', key: 'title' },
    {
      title: t('notes.columnStatus'),
      dataIndex: 'status',
      key: 'status',
      render: (s: IMaintenanceNote['status']) => (
        <Tag color={s === 'open' ? 'orange' : 'green'}>{s}</Tag>
      ),
    },
    {
      title: t('notes.columnCreated'),
      dataIndex: 'createdAt',
      key: 'createdAt',
      render: (date: string) => new Date(date).toLocaleDateString(),
    },
    {
      title: t('notes.columnActions'),
      key: 'actions',
      render: (_: unknown, record: IMaintenanceNote) => (
        <Button danger type="text" onClick={() => handleDelete(record.id)}>
          {t('general.delete')}
        </Button>
      ),
    },
  ];

  return (
    <Flex vertical gap="middle">
      <Flex justify="space-between" align="center">
        <h1>{t('notes.title')}</h1>
        <Button type="primary" onClick={() => setModalOpen(true)}>
          {t('notes.addNote')}
        </Button>
      </Flex>
      <Flex gap="small" align="center">
        {statusFilterOptions.map((opt) => (
          <Button
            key={opt.value}
            type={status === opt.value ? 'primary' : 'default'}
            onClick={() => setStatus(opt.value as StatusFilter)}
          >
            {opt.label}
          </Button>
        ))}
      </Flex>
      <Table
        loading={isLoading}
        dataSource={data}
        columns={columns}
        rowKey="id"
        locale={{ emptyText: t('general.noData') }}
      />
      <AddNoteModal
        open={modalOpen}
        onClose={() => setModalOpen(false)}
      />
    </Flex>
  );
};

export default MaintenanceNoteList;
