import { App, Form, Input, Modal, Select } from 'antd';
import { useTranslation } from 'react-i18next';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import type { ICreateMaintenanceNoteDto } from './types';
import type { ProblemDetails } from '../types/api';

interface IAddNoteModalProps {
  open: boolean;
  onClose: () => void;
}

export const AddNoteModal = ({ open, onClose }: IAddNoteModalProps) => {
  const [t] = useTranslation();
  const { notification } = App.useApp();
  const [form] = Form.useForm<ICreateMaintenanceNoteDto>();
  const queryClient = useQueryClient();

  const mutation = useMutation({
    mutationFn: async (values: ICreateMaintenanceNoteDto) => {
      const res = await fetch('/api/maintenance-notes', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(values),
      });
      if (!res.ok) throw await res.json();
      return res.json();
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['maintenance-notes'] });
      form.resetFields();
      onClose();
    },
  });

  const handleOk = async () => {
    try {
      const values = await form.validateFields();
      await mutation.mutateAsync(values);
    } catch (error) {
      if (error && typeof error === 'object' && 'errorFields' in error) return;
      const err = error as ProblemDetails;
      notification.error({
        message: err.title ?? t('errors.operationFailed'),
        description: err.detail,
      });
    }
  };

  const handleCancel = () => {
    form.resetFields();
    onClose();
  };

  const statusOptions = [
    { value: 'open', label: t('notes.filterOpen') },
    { value: 'resolved', label: t('notes.filterResolved') },
  ];

  return (
    <Modal
      title={t('notes.addNote')}
      open={open}
      onOk={handleOk}
      onCancel={handleCancel}
      okText={t('general.save')}
      cancelText={t('general.cancel')}
      confirmLoading={mutation.isPending}
    >
      <Form form={form} layout="vertical" initialValues={{ status: 'open' }}>
        <Form.Item
          name="title"
          label={t('notes.formTitle')}
          rules={[{ required: true, message: t('notes.titleRequired') }]}
        >
          <Input />
        </Form.Item>
        <Form.Item name="description" label={t('notes.formDescription')}>
          <Input.TextArea rows={3} />
        </Form.Item>
        <Form.Item name="status" label={t('notes.formStatus')}>
          <Select options={statusOptions} />
        </Form.Item>
      </Form>
    </Modal>
  );
};
