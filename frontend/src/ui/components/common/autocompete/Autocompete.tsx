import React from 'react';
import { Autocomplete, Box, TextField, Typography } from '@mui/material';

export interface Option {
  id: number;
  label: string;
}

interface AutocompleteProps {
  label: string;
  options: Option[];
  value: Option | null;
  onChange: (value: Option | null) => void;
  placeholder?: string;
  disabled?: boolean;
  fullWidth?: boolean;
  required?: boolean;
}

const AutocompleteSelect: React.FC<AutocompleteProps> = ({
  label,
  options,
  value,
  onChange,
  placeholder = 'Select...',
  disabled = false,
  fullWidth = false,
  required = false,
}) => {
  return (
    <Box>
      {label && (
          <Typography variant="body1" gutterBottom>
            {label} {required && <span style={{ color: "red" }}>*</span>}
          </Typography>
      )}
      <Autocomplete
        disablePortal
        options={options}
        getOptionLabel={(option) => option.label}
        value={value}
        onChange={(_, newValue) => onChange(newValue)}
        disabled={disabled}
        fullWidth={fullWidth}
        renderInput={(params) => (
          <TextField
            placeholder={placeholder}
            variant="outlined"
            {...(params as any)}
          />
      )}
    />
    </Box>
  );
};

export default AutocompleteSelect;
