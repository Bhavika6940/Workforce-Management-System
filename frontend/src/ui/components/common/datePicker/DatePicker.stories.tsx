import { useState } from 'react';
import type { Meta, StoryObj } from '@storybook/react-webpack5';
import DatePicker from '../datePicker/DatePicker';
import { LocalizationProvider } from '@mui/x-date-pickers';
import { AdapterDateFns } from '@mui/x-date-pickers/AdapterDateFns';

const meta: Meta<typeof DatePicker> = {
  title: 'Components/DatePicker',
  component: DatePicker,
};

export default meta;

type Story = StoryObj<typeof DatePicker>;

export const Default: Story = {
  render: () => {
    const [date, setDate] = useState<Date | null>(new Date());

    return (
      <DatePicker
        label="Default Date Picker"
        value={date}
        onChange={setDate}
      />
    );
  },
};

export const WithValidation: Story = {
  render: () => {
    const [date, setDate] = useState<Date | null>(null);

    return (
      <DatePicker
        label="Required Date"
        value={date}
        onChange={setDate}
        required
        error={!date}
        helperText={!date ? "Date is required" : ""}
      />
    );
  },
};

export const WithMinMaxDate: Story = {
  render: () => {
    const [date, setDate] = useState<Date | null>(new Date());

    const minDate = new Date();
    minDate.setDate(minDate.getDate() - 7);

    const maxDate = new Date();
    maxDate.setDate(maxDate.getDate() + 7);

    return (
      <DatePicker
        label="Date with Range"
        value={date}
        onChange={setDate}
        minDate={minDate}
        maxDate={maxDate}
      />
    );
  },
};

export const Disabled: Story = {
  render: () => {
    const [date, setDate] = useState<Date | null>(new Date());

    return (
      <DatePicker
        label="Disabled Picker"
        value={date}
        onChange={setDate}
        disabled
      />
    );
  },
};