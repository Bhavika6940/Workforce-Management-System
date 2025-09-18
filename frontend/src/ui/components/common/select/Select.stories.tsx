import { useState } from 'react';
import type { Meta, StoryObj } from '@storybook/react-webpack5';
import Select, {type Option } from '../select/Select';

const meta: Meta<typeof Select> = {
  title: 'Components/Select',
  component: Select,
  tags: ['autodocs'],
};

export default meta;
type Story = StoryObj<typeof Select>;

const dummyOptions: Option[] = [
  { label: 'Apple', value: 'apple' },
  { label: 'Banana', value: 'banana' },
  { label: 'Cherry', value: 'cherry' },
  { label: 'Date', value: 'date' },
];

export const SingleSelect: Story = {
  render: (args) => {
    const [value, setValue] = useState<string>('banana');

    return (
      <Select
        {...args}
        value={value}
        onChange={(e) => setValue(e.target.value as string)}
      />
    );
  },
  args: {
    label: 'Select a fruit',
    options: dummyOptions,
    multiple: false,
    id: 'single-select',
  },
};

export const MultiSelect: Story = {
  render: (args) => {
    const [value, setValue] = useState<string[]>(['apple', 'cherry']);

    return (
      <Select
        {...args}
        value={value}
        onChange={(e) => setValue(e.target.value as string[])}
      />
    );
  },
  args: {
    label: 'Select fruits',
    options: dummyOptions,
    multiple: true,
    id: 'multi-select',
  },
};