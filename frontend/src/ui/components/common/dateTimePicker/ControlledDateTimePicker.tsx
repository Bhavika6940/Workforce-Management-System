// components/ControlledDateTimePicker.tsx
import React from "react";
import { Controller, type Control } from "react-hook-form";
import DateTimePicker from "../dateTimePicker/DateTimePicker"; 

interface ControlledDateTimePickerProps {
  name: string;
  control: Control<any>;
  label: string;
  minDateTime?: Date | undefined;
  disabled?: boolean;
  required?: boolean;
  ampm?: boolean;
}

const ControlledDateTimePicker: React.FC<ControlledDateTimePickerProps> = ({
  name,
  control,
  label,
  minDateTime,
  disabled = false,
  required = false,
  ampm = false
}) => {
  return (
    <Controller
      name={name}
      control={control}
      // rules={{
      //   required: "Interview date is required",
      //   validate: (value) =>
      //     value && value > new Date() ? true : "Date must be in the future",
      // }}
      render={({ field, fieldState }) => (
        <DateTimePicker
          label={label}
          value={field.value}
          onChange={field.onChange}
          error={!!fieldState.error}
          helperText={fieldState.error?.message}
          minDateTime={minDateTime}
          disabled={disabled}
          required={required}
          ampm={ampm}
        />
      )}
    />
  );
};

export default ControlledDateTimePicker;
