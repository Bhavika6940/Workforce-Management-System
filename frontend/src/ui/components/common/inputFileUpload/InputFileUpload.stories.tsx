import type { Meta, StoryObj } from '@storybook/react-webpack5';
import InputFileUpload from '../inputFileUpload/InputFileUpload';

const meta: Meta<typeof InputFileUpload> = {
  title: 'Components/InputFileUpload',
  component: InputFileUpload,
  tags: ['autodocs'],
  parameters: {
    layout: 'centered',
  },
};

export default meta;

type Story = StoryObj<typeof InputFileUpload>;

export const Default: Story = {
  args: {
    label: 'Upload Dummy File',
    multiple: false,
    accept: '.txt,.pdf,.docx',
    variant: 'contained',
   onFileSelect: (files) => {
    const file = files?.[0];
    if (file) {
        alert(`Dummy file "${file.name}" uploaded successfully!`);
    }
    },
  },
};
