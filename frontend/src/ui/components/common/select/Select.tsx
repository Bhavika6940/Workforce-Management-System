import React from 'react';
import {
  MenuItem,
  Select as MuiSelect,
  Checkbox,
  ListItemText,
  OutlinedInput,
  type SelectChangeEvent,
  Box,
  Typography,
} from '@mui/material';

export interface Option {
  label: string;
  value: string | number;
}

export interface SelectProps {
  label: string;
  options: Option[];
  value: string | string[];
  onChange: (event: SelectChangeEvent<string[] | string>) => void;
  multiple?: boolean;
  disabled?: boolean;
  id?: string;
  fullWidth?: boolean;
  required: boolean;
}

const Select: React.FC<SelectProps> = ({
  label,
  options,
  value,
  onChange,
  multiple = false,
  disabled = false,
  id,
  fullWidth = true,
  required = false
}) => {
  return (
    <Box>
      {label && (
          <Typography variant="body1" gutterBottom>
            {label} {required && <span style={{ color: "red" }}>*</span>}
          </Typography>
      )}
      <MuiSelect
        labelId={`${id}-label`}
        {...(id ? { id } : {})}       
        multiple={multiple}
        value={value}
        onChange={onChange}
        input={<OutlinedInput label={label} />}
        renderValue={(selected) =>
          Array.isArray(selected)
            ? selected.map((val) => options.find((o) => o.value === val)?.label).join(', ')
            : options.find((o) => o.value === selected)?.label
        }
        disabled={disabled}
        fullWidth={fullWidth}
      >
        {options.map((option) => (
          <MenuItem key={option.value} value={option.value}>
            {multiple && (
              <Checkbox 
                checked = {Array.isArray(value) && (value as string[]).includes(option.value as string)}
              />
            )}
            <ListItemText primary={option.label} />
          </MenuItem>
        ))}
      </MuiSelect>
    </Box>
  );
};

export default Select;
