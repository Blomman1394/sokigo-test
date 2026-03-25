import { App, ConfigProvider } from 'antd';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import type { ReactNode } from 'react';
import { MemoryRouter } from 'react-router';
import '../i18n';

interface IProvidersForTestsProps {
  children: ReactNode;
  initialPath?: string;
}

export const ProvidersForTests = ({ children, initialPath = '/' }: IProvidersForTestsProps) => {
  const queryClient = new QueryClient({
    defaultOptions: {
      queries: { retry: false },
    },
  });

  return (
    <QueryClientProvider client={queryClient}>
      <ConfigProvider>
        <App>
          <MemoryRouter initialEntries={[initialPath]}>{children}</MemoryRouter>
        </App>
      </ConfigProvider>
    </QueryClientProvider>
  );
};
