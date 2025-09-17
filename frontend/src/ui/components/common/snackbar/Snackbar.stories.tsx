import { useState, useEffect } from 'react';
import type { Meta, StoryObj } from '@storybook/react-webpack5';
import Snackbar from '../snackbar/Snackbar';

const meta: Meta<typeof Snackbar> = {
  title: 'Components/Snackbar',
  component: Snackbar,
};

export default meta;

type Story = StoryObj<typeof Snackbar>;

export const SuccessMessage: Story = {
  render: () => {
    const [open, setOpen] = useState(false);

    useEffect(() => {
      const timer = setTimeout(() => setOpen(true), 1000);
      return () => clearTimeout(timer);
    }, []);

    return (
      <Snackbar
        open={open}
        message="User deleted successfully!"
        severity="success"
        onClose={() => setOpen(false)}
      />
    );
  },
};

export const ErrorMessage: Story = {
  render: () => {
    const [open, setOpen] = useState(true);

    return (
      <Snackbar
        open={open}
        message="Failed to delete user!"
        severity="error"
        onClose={() => setOpen(false)}
      />
    );
  },
};
