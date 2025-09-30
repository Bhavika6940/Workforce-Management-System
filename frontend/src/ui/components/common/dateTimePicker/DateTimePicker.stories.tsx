import { useState } from "react";
import type { Meta, StoryObj } from "@storybook/react-webpack5";
import DateTimePickerField from "../dateTimePicker/DateTimePicker";
import { LocalizationProvider } from "@mui/x-date-pickers";
import { AdapterDateFns } from "@mui/x-date-pickers/AdapterDateFns";

const meta: Meta<typeof DateTimePickerField> = {
  title: "Components/DateTimePickerField",
  component: DateTimePickerField,
  tags: ["autodocs"],
};

export default meta;
type Story = StoryObj<typeof DateTimePickerField>;

export const Default: Story = {
  render: () => {
    const [value, setValue] = useState<Date | null>(new Date());

    return (
      <LocalizationProvider dateAdapter={AdapterDateFns}>
        <DateTimePickerField
          label="Select Interview Date"
          value={value}
          onChange={setValue}
          error={value !== null && value <= new Date()}
          helperText={
            value !== null && value <= new Date()
              ? "Date must be in the future"
              : ""
          }
        />
      </LocalizationProvider>
    );
  },
};