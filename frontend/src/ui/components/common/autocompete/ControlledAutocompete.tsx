import React from 'react';
import { Controller, type Control } from 'react-hook-form';
import AutocompleteSelect, { type Option } from '../autocompete/Autocompete';

interface ControlledAutocompleteProps {
  name: string;
  control: Control<any>;
  label: string;
  options: Option[];
  placeholder?: string;
  disabled?: boolean;
  fullWidth?: boolean;
}

const ControlledAutocomplete: React.FC<ControlledAutocompleteProps> = ({
  name,
  control,
  label,
  options,
  placeholder = 'Select...',
  disabled = false,
  fullWidth = false,
}) => {
  return (
    <Controller
      name={name}
      control={control}
      render={({ field }) => (
        <AutocompleteSelect
          label={label}
          options={options}
          value={field.value}
          onChange={field.onChange}
          placeholder={placeholder}
          disabled={disabled}
          fullWidth={fullWidth}
        />
      )}
    />
  );
};

export default ControlledAutocomplete;
