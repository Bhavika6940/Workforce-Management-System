import React, { useState } from 'react';
import {type  Meta, type  StoryObj } from '@storybook/react-webpack5';
import DataTableGrid from './DataTableGrid';
import { type GridColDef } from '@mui/x-data-grid';
import { Button } from '@mui/material';

interface DummyRow {
  id: number;
  name: string;
  email: string;
  role: string;
}

const dummyData: DummyRow[] = Array.from({ length: 25 }, (_, i) => ({
  id: i + 1,
  name: `User ${i + 1}`,
  email: `user${i + 1}@example.com`,
  role: i % 2 === 0 ? 'Admin' : 'User',
}));

const columns: GridColDef[] = [
  { field: 'name', headerName: 'Name', width: 150 },
  { field: 'email', headerName: 'Email', width: 200 },
  { field: 'role', headerName: 'Role', width: 120 },
];

const meta: Meta<typeof DataTableGrid<DummyRow>> = {
  title: 'Components/DataTableGrid',
  component: DataTableGrid,
  tags: ['autodocs'],
};

export default meta;

type Story = StoryObj<typeof DataTableGrid<DummyRow>>;

export const Default: Story = {
  render: () => {
    const [currentPage, setCurrentPage] = useState(1);
    const pageSize = 10;
    const paginatedRows = dummyData.slice((currentPage - 1) * pageSize, currentPage * pageSize);

    return (
      <DataTableGrid<DummyRow>
        rows={paginatedRows}
        columns={columns}
        totalRows={dummyData.length}
        currentPage={currentPage}
        pageSize={pageSize}
        onPageChange={setCurrentPage}
        actions={(row) => (
            <>
                <Button onClick={() => alert(`View ${row.name}`)}>View</Button>
                <Button onClick={() => alert(`Edit ${row.name}`)}>Edit</Button>
                <Button onClick={() => alert(`Delete ${row.name}`)}>Delete</Button>
            </>
        )}
      />
    );
  },
};
