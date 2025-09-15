import React from "react";
import { TextField, Typography } from "@mui/material";


interface InputProps {
  label: string;
  variant?: "outlined" | "filled" | "standard";
  type?: string;
  name: string;
  value: string | number | boolean;
  onChange?: (e: React.ChangeEvent<any>) => void;
  placeholder?: string;
  error?: string;
  required?: boolean;
  disabled?: boolean;
  readonly?: boolean;
  fullWidth?: boolean;
}

const Input : React.FC<InputProps> = ({ 
    label, 
    variant = "outlined", 
    type = "text", 
    name, 
    value, 
    onChange, 
    placeholder = " ", 
    error = "", 
    required, 
    disabled = false,
    readonly = false,
    fullWidth = false
}) => {
  return (
    <div>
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
        error={!!error}
        slotProps={{
          input: {
            readOnly: readonly,
          },
        }}
        fullWidth={fullWidth} 
      />

      { error && (<Typography variant="caption" color="error">{error}</Typography>)}
    </div>
  )
}

export default Input;