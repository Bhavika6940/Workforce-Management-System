import React from "react";
import { Controller, type Control } from "react-hook-form";
import DatePicker from "../datePicker/DatePicker"

interface ControlledDatePickerProps {
  name: string;
  control: Control<any>;
  label: string;
  minDate?: Date;
  maxDate?: Date;
  disabled?: boolean;
  required?: boolean;
}

const ControlledDatePicker: React.FC<ControlledDatePickerProps> = ({
  name,
  control,
  label,
  minDate,
  maxDate,
  disabled = false,
  required = false,
}) => {
  return (
      <Controller
        name={name}
        control={control}
        render={({ field, fieldState }) => (
          <DatePicker
            label={label}
            value={field.value ? field.value : null}
            onChange={field.onChange}
            error={!!fieldState.error}
            helperText={fieldState.error?.message}
            {...(minDate ? { minDate } : {})}
            {...(maxDate ? { maxDate } : {})}
            disabled={disabled}
            required={required}
          />
        )}
      />
  );
};

export default ControlledDatePicker;
