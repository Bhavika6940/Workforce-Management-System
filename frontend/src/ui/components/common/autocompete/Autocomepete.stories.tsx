import React, { useState } from 'react';
import type { Meta, StoryObj } from '@storybook/react-webpack5';
import AutocompleteSelect, { type Option } from '../autocompete/Autocompete';

const meta: Meta<typeof AutocompleteSelect> = {
  title: 'Components/AutocompleteSelect',
  component: AutocompleteSelect,
};

export default meta;

type Story = StoryObj<typeof AutocompleteSelect>;

const dummyOptions: Option[] = [
  { id: 1, label: 'John Doe' },
  { id: 2, label: 'Jane Smith' },
  { id: 3, label: 'Alice Johnson' },
  { id: 4, label: 'Bob Brown' },
];

export const Default: Story = {
  render: () => {
    const [selected, setSelected] = useState<Option | null>(null);

    return (
      <AutocompleteSelect
        label="Select User"
        options={dummyOptions}
        value={selected}
        onChange={setSelected}
        placeholder="Choose a user"
        fullWidth
      />
    );
  },
};
