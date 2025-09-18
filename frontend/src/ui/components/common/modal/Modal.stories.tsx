import { useState } from 'react';
import type { Meta, StoryObj } from '@storybook/react-webpack5';
import Modal, {type ModalProps } from './Modal';
import { Button, Box } from '@mui/material';

const meta: Meta<typeof Modal> = {
  title: 'Components/Modal',
  component: Modal,
};

export default meta;

type Story = StoryObj<typeof Modal>;

const Template = (args: ModalProps) => {
  const [open, setOpen] = useState(args.isOpen);

  return (
    <Box>
      <Button onClick={() => setOpen(true)}>Open Modal</Button>
      <Modal {...args} isOpen={open} onClose={() => setOpen(false)} />
    </Box>
  );
};

export const DefaultModal: Story = {
  render: () => Template({
    isOpen: true,
    title: 'Default Modal',
    children: 'This is a simple modal body text.',
    onClose: () => {},
  }),
};

export const ModalWithFooter: Story = {
  render: () => Template({
    isOpen: true,
    title: 'Modal with Footer',
    children: 'This modal has a footer with Save/Cancel buttons.',
    footer: (
      <Box display="flex" justifyContent="flex-end" gap={1}>
        <Button variant="outlined">Cancel</Button>
        <Button variant="contained">Save</Button>
      </Box>
    ),
    onClose: () => {},
  }),
};

export const ModalWithLongContent: Story = {
  render: () => Template({
    isOpen: true,
    title: 'Long Content Modal',
    children: (
      <div>
        {[...Array(30)].map((_, i) => (
          <p key={i}>This is line {i + 1}</p>
        ))}
      </div>
    ),
    onClose: () => {},
  }),
};

export const ClosedModal: Story = {
  render: () => Template({
    isOpen: false,
    title: 'Closed Modal',
    children: "You shouldn't see this because modal is closed.",
    onClose: () => {},
  }),
};
