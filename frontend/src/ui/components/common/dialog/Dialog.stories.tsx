import { useState } from 'react';
import type { Meta, StoryObj } from '@storybook/react-webpack5';
import Dialog from '../dialog/Dialog';

const meta: Meta<typeof Dialog> = {
  title: 'Components/Dialog',
  component: Dialog,
};

export default meta;

type Story = StoryObj<typeof Dialog>;

export const Default: Story = {
  render: () => {
    const [open, setOpen] = useState(true);

    const handleClose = () => setOpen(false);
    const handleConfirm = () => {
      console.log('Confirmed delete action');
      setOpen(false);
    };

    return (
      <Dialog
        open={open}
        title="Delete User"
        description="Are you sure you want to delete user John Doe?"
        onClose={handleClose}
        onConfirm={handleConfirm}
      />
    );
  },
};
