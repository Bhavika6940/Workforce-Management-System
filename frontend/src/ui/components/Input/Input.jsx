import React from "react";
import PropTypes from "prop-types";
import { TextField, Typography } from "@mui/material";

const Input = ({ label, variant, type, name, value, onChange, placeholder, error, required, disabled}) => {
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
        fullWidth 
      />

      { error && (<Typography variant="caption" color="error">{error}</Typography>)}
    </div>
  )
}

Input.propTypes = {
  label: PropTypes.string.isRequired,
  type: PropTypes.string,
  value: PropTypes.oneOfType([PropTypes.string, PropTypes.number]).isRequired,
  variant: PropTypes.oneOf(["outlined", "filled", "standard"]),
  onChange: PropTypes.func.isRequired,
  placeholder: PropTypes.string,
  error: PropTypes.string,
  required: PropTypes.bool,
  disabled: PropTypes.bool,
}

Input.defaultProps = {
  type: "text",
  variant: "",
  placeholder: "",
  error: "",
  required: false,
  disabled: false
}

export default Input;