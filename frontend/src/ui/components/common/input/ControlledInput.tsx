import React from 'react';
import { Controller, type Control, type FieldValues, type Path } from 'react-hook-form';
import Input, { type InputProps } from '../input/Input';

type ControlledInputProps<T extends FieldValues> = {
  name: Path<T>;
  control: Control<T>;
} & Omit<InputProps, 'name' | 'value' | 'onChange' | 'onBlur'>;

const ControlledInput = <T extends FieldValues>({
  name,
  control,
  type = 'text',
  ...rest
}: ControlledInputProps<T>) => (
  <Controller
    name={name}
    control={control}
    render={({ field, fieldState }) => (
      <Input
        {...field}
        {...rest}
        type={type}
        onChange={(e) => {
          const value = type === 'number' ? Number(e.target.value) : e.target.value;
          field.onChange(value);
        }}
        error={!!fieldState.error}
        helperText={fieldState.error?.message}
      />
    )}
  />
);

export default ControlledInput;
