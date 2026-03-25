// FIX: Removed unused imports (useEffect, useMemo, useState) — none of them were needed
import { Form, Input, Select } from 'antd';
import { useTranslation } from 'react-i18next';

type Status = 'all' | 'open' | 'resolved';

interface IStatusFilterProps {
  initialStatus?: Status;
  onStatusChange: (status: Status) => void;
  onSearch: (query: string) => void;
}

export const StatusFilter = ({ initialStatus = 'all', onStatusChange, onSearch }: IStatusFilterProps) => {
  const [t] = useTranslation();
  const [form] = Form.useForm();

  // FIX: Removed useEffect that reset the form — should be handled in event handlers, not effects
  // FIX: Removed useState(isOpen) — was only used by the removed useEffect
  // FIX: Removed handleClose — became unused after cleanup

  // FIX: Removed useMemo around statusOptions — unnecessary for a simple static array
  const statusOptions = [
    { value: 'all', label: t('statusFilter.all') },
    { value: 'open', label: t('statusFilter.open') },
    { value: 'resolved', label: t('statusFilter.resolved') },
  ];

  return (
    <Form form={form} layout="inline">
      <Form.Item name="search" label={t('statusFilter.search')}>
        {/* FIX: Tog bort autoFocus — AGENTS.md förbjuder autoFocus på Input */}
        <Input
          placeholder={t('statusFilter.searchPlaceholder')}
          onChange={(e) => onSearch(e.target.value)}
        />
      </Form.Item>
      <Form.Item name="status" label={t('statusFilter.status')}>
        {/* FIX: Ersatte Select.Option med options-prop — Select.Option är deprecated */}
        <Select
          defaultValue={initialStatus}
          onChange={onStatusChange}
          options={statusOptions}
        />
      </Form.Item>
    </Form>
  );
};
