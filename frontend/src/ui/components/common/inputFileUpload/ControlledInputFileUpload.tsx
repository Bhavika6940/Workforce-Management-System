import React from 'react';
import { Controller, type Control, type FieldValues, type Path } from 'react-hook-form';
import InputFileUpload, { type InputFileUploadProps } from '../inputFileUpload/InputFileUpload';

interface ControlledFileUploadProps<T extends FieldValues> extends Omit<InputFileUploadProps, 'onFileSelect'> {
  name: Path<T>;
  control: Control<T>;
  variant?: 'contained'| 'outlined' | 'text'  ;
}

function ControlledInputFileUpload<T extends FieldValues>({
  name,
  control,
  label,
  multiple = false,
  accept = '*',
  disabled = false,
  variant = 'contained',
}: ControlledFileUploadProps<T>) {
  return (
    <Controller
      name={name}
      control={control}
      render={({ field, fieldState }) => (
        <InputFileUpload
          label={label}
          multiple={multiple}
          accept={accept}
          disabled={disabled}
          variant={variant}
          onFileSelect={(files) => {
            const file = multiple ? files : files?.[0] || null;
            field.onChange(file);
          }}
        error={!!fieldState.error}
        helperText={fieldState.error?.message}
        />
      )}
    />
  );
}

export default ControlledInputFileUpload;
