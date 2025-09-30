import React from 'react';
import { Controller, type Control, type FieldValues, type Path } from 'react-hook-form';
import Select, { type Option } from '../select/Select';
import type { SelectChangeEvent } from '@mui/material';

interface ControlledSelectProps<T extends FieldValues> {
  name: Path<T>;
  control: Control<T>;
  label: string;
  options: Option[];
  multiple?: boolean;
  disabled?: boolean;
  id: string;
  fullWidth?: boolean;
  required?: boolean;
}

function ControlledSelect<T extends FieldValues>({
  name,
  control,
  label = "Select..",
  options,
  multiple = false,
  disabled = false,
  id,
  fullWidth = true,
  required = false
}: ControlledSelectProps<T>) {
  return (
    <Controller
      name={name}
      control={control}
      render={({ field, fieldState }) => (
        <Select
          id={id}
          label={label}
          options={options}
          value={field.value ?? (multiple ? [] : '')}
          onChange={(event: SelectChangeEvent<string | string[]>) => {
            field.onChange(event.target.value);
          }}
          multiple={multiple}
          disabled={disabled}
          error={!!fieldState.error}
          helperText={fieldState.error?.message}
          fullWidth={fullWidth}
          required={required}
        />
      )}
    />
  );
}

export default ControlledSelect;
