import React, { useState } from 'react';
import type { Meta, StoryObj } from '@storybook/react-webpack5';
import Checkbox from '../checkbox/Checkbox';

const meta: Meta<typeof Checkbox> = {
  title: 'Components/Checkbox',
  component: Checkbox,
  tags: ['autodocs'],
};

export default meta;
type Story = StoryObj<typeof Checkbox>;

export const Default: Story = {
  render: (args) => {
    const [checked, setChecked] = useState(false);

    return (
      <Checkbox
        {...args}
        checked={checked}
        onChange={(e) => setChecked(e.target.checked)}
      />
    );
  },
  args: {
    label: 'Accept Terms & Conditions',
    disabled: false,
    id: 'terms-checkbox',
  },
};

export const Disabled: Story = {
  render: (args) => (
    <Checkbox {...args} checked={false} onChange={() => {}} />
  ),
  args: {
    label: 'Disabled Checkbox',
    disabled: true,
    id: 'disabled-checkbox',
  },
};
