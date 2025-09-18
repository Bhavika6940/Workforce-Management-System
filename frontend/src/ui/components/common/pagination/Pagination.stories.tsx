import { useState } from 'react';
import type { Meta, StoryObj } from '@storybook/react-webpack5';
import Pagination from './Pagination';

const meta: Meta<typeof Pagination> = {
  title: 'Components/Pagination',
  component: Pagination,
};

export default meta;

type Story = StoryObj<typeof Pagination>;

const Template = (args: any) => {
  const [page, setPage] = useState(args.currentPage);
  return (
    <Pagination
      {...args}
      currentPage={page}
      onPageChange={(newPage: number) => setPage(newPage)}
    />
  );
};

export const Default: Story = {
  render: () =>
    Template({
      totalPages: 10,
      currentPage: 1,
      showFirstLast: true,
      showPrevNext: true,
    }),
};

export const MiddlePage: Story = {
  render: () =>
    Template({
      totalPages: 10,
      currentPage: 5,
      showFirstLast: true,
      showPrevNext: true,
    }),
};

export const FewPages: Story = {
  render: () =>
    Template({
      totalPages: 3,
      currentPage: 1,
      showFirstLast: true,
      showPrevNext: true,
    }),
};

export const WithoutFirstLastPrevNext: Story = {
  render: () =>
    Template({
      totalPages: 10,
      currentPage: 5,
      showFirstLast: false,
      showPrevNext: false,
    }),
};
