// components/ControlledDateTimePicker.tsx
import React from "react";
import { Controller, type Control } from "react-hook-form";
import DateTimePicker from "../dateTimePicker/DateTimePicker"; 

interface ControlledDateTimePickerProps {
  name: string;
  control: Control<any>;
  label: string;
  minDateTime?: Date | undefined;
  maxDateTime?: Date | undefined;
  disabled?: boolean;
  required?: boolean;
  ampm?: boolean;
}

const ControlledDateTimePicker: React.FC<ControlledDateTimePickerProps> = ({
  name,
  control,
  label,
  minDateTime,
  maxDateTime,
  disabled = false,
  required = false,
  ampm = false
}) => {
  return (
    <Controller
      name={name}
      control={control}
      render={({ field, fieldState }) => (
        <DateTimePicker
          label={label}
          value={field.value}
          onChange={field.onChange}
          error={!!fieldState.error}
          helperText={fieldState.error?.message}
          minDateTime={minDateTime}
          maxDateTime={maxDateTime}
          disabled={disabled}
          required={required}
          ampm={ampm}
        />
      )}
    />
  );
};

export default ControlledDateTimePicker;
