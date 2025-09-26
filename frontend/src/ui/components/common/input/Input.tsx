import React from "react";
import { Box, TextField, Typography } from "@mui/material";


export interface InputProps {
  label: string;
  variant?: "outlined" | "filled" | "standard";
  type?: string;
  name: string;
  value: string | number | boolean;
  onChange?: (e: React.ChangeEvent<any>) => void;
  placeholder?: string;
  error?: boolean;
  helperText?: string | undefined;
  required?: boolean;
  disabled?: boolean;
  readonly?: boolean;
  fullWidth?: boolean;
  multiline?: boolean;
  rows?: number;
  accept?: string;
}

const Input : React.FC<InputProps> = ({ 
    label, 
    variant = "outlined", 
    type = "text", 
    name, 
    value, 
    onChange, 
    placeholder = " ", 
    error = false,
    helperText = "", 
    required, 
    disabled = false,
    readonly = false,
    fullWidth = false,
    multiline = false,
    rows = 4,
    accept
}) => {
  return (
    <Box>
      {label && (
          <Typography variant="body1" gutterBottom>
            {label} {required && <span style={{ color: "red" }}>*</span>}
          </Typography>
      )}
      <TextField 
        variant={variant} 
        type={type}
        name={name}
        value={value}
        onChange={onChange}
        placeholder={placeholder}
        disabled={disabled}
        error={error}
        helperText={helperText}
        slotProps={{
          input: {
            readOnly: readonly,
          },
        }}
        fullWidth={fullWidth} 
        multiline={multiline}
        rows={rows}
      />
    </Box>
  )
}

export default Input;