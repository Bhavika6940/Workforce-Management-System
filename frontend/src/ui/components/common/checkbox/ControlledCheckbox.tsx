import React from 'react';
import { Controller, type Control, type ControllerRenderProps, type FieldValues, type Path } from 'react-hook-form';
import Checkbox from '../checkbox/Checkbox';

interface ControlledCheckboxProps<T extends FieldValues> {
  name: Path<T>;
  control: Control<T>;
  label: string;
  disabled?: boolean;
  render?: (field: ControllerRenderProps<T, any>) => React.ReactNode;
}

function ControlledCheckbox<T extends FieldValues>({
  name,
  control,
  label,
  disabled = false,
}: ControlledCheckboxProps<T>) {
  return (
    <Controller
      name={name}
      control={control}
      render={({ field }) => (
        <Checkbox
          label={label}
          checked={field.value ?? false}
          onChange={(e) => field.onChange(e.target.checked)}
          disabled={disabled}
        />
      )}
    />
  );
}

export default ControlledCheckbox;
