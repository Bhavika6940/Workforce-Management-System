import React from "react";
import PropTypes from "prop-types";
import { Button as MuiButton } from '@mui/material';

const Button = ({ label, variant, styleType, size, disabled, fullWidth, onClick }) => {
  let color = "primary";
  if(variant === "secondary") color = "secondary";
  if(variant === "danger") color = "error";

  return (
  <MuiButton 
    variant = {styleType} 
    color = {color}
    size= {size}
    disabled = {disabled}
    onClick = {onClick}
    fullWidth={fullWidth}
  >
    {label}
  </MuiButton>
  );
};

Button.propTypes = {
  label: PropTypes.string.isRequired,
  variant: PropTypes.oneOf(["primary", "secondary", "danger"]),
  styleType: PropTypes.oneOf([ "contained", "outlined", "text"]),
  size: PropTypes.oneOf(["small", "medium", "large"]),
  disabled: PropTypes.bool,
  fullWidth: PropTypes.bool,
  onClick: PropTypes.func
}

Button.defaultProps = {
  variant: "primary",
  styleType: "contained",
  size: "medium",
  disabled: false,
  fullWidth: false,
  onClick: undefined
}

export default Button;