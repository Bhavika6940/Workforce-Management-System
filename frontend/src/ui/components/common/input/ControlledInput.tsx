import React from 'react';
import { Controller, type Control, type FieldValues, type Path } from 'react-hook-form';
import Input, {type InputProps}  from '../input/Input'; 

type ControlledInputProps<T extends FieldValues> = {
  name: Path<T>;
  control: Control<T>
} & Omit<InputProps, "name" | "value" | "onChange" | "onBlur">;

function ControlledInput<T extends FieldValues>({
  name,
  control,
  ...rest 
}: ControlledInputProps<T>) {
  return (
    <Controller
      name={name}
      control={control}
      render={({ field, fieldState }) => (
        <Input
          {...field}
          {...rest}
          error={!!fieldState.error}
          helperText={fieldState.error?.message}
        />
      )}
    />
  );
}

export default ControlledInput;
