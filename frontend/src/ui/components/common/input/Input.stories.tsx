import { useState } from 'react';
import type { Meta, StoryObj } from '@storybook/react-webpack5';
import Input from './Input';

const meta: Meta<typeof Input> = {
  title: 'Components/Input',
  component: Input,
};

export default meta;

type Story = StoryObj<typeof Input>;

export const DefaultTextInput: Story = {
  render: () => {
    const [value, setValue] = useState('');
    return (
      <Input
        label="Name"
        name="name"
        value={value}
        onChange={(e) => setValue(e.target.value)}
      />
    );
  },
};

export const EmailInputWithPlaceholder: Story = {
  render: () => {
    const [value, setValue] = useState('');
    return (
      <Input
        label="Email"
        type="email"
        name="email"
        variant="outlined"
        placeholder="Enter your email"
        value={value}
        onChange={(e) => setValue(e.target.value)}
      />
    );
  },
};

export const PasswordInput: Story = {
  render: () => {
    const [value, setValue] = useState('');
    return (
      <Input
        label="Password"
        type="password"
        name="password"
        variant="outlined"
        value={value}
        onChange={(e) => setValue(e.target.value)}
      />
    );
  },
};

export const InputWithErrorMessage: Story = {
  render: () => {
    const [value, setValue] = useState('');
    return (
      <Input
        label="Username"
        variant="outlined"
        name="username"
        value={value}
        onChange={(e) => setValue(e.target.value)}
        error={true}
        helperText="Username is required"
      />
    );
  },
};

export const DisabledInput: Story = {
  render: () => (
    <Input
      label="Disabled Field"
      variant="outlined"
      name="disabled"
      value="Can't edit this"
      disabled
      onChange={() => {}}
    />
  ),
};

export const RequiredField: Story = {
  render: () => {
    const [value, setValue] = useState('');
    return (
      <Input
        label="Required Field"
        value={value}
        variant="outlined"
        name="required"
        onChange={(e) => setValue(e.target.value)}
        required
      />
    );
  },
};

export const MulilineTextInput: Story = {
  render: () => {
    const [value, setValue] = useState('');
    return (
      <Input
        label="Name"
        name="name"
        value={value}
        onChange={(e) => setValue(e.target.value)}
        multiline
        rows={4}
      />
    );
  },
};
