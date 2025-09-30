import React from "react";
import { Button as MuiButton } from '@mui/material';

export interface ButtonProps {
  label: string;
  type?: "button" | "submit" | "reset"; 
  variant?: "primary" | "secondary" | "danger" | "success";
  styleType?: "contained" | "outlined" | "text";
  size?: "small" | "medium" | "large";
  disabled?: boolean;
  fullWidth?: boolean;
  onClick?: (e: React.MouseEvent<HTMLButtonElement>) => void;
}

const Button : React.FC<ButtonProps> = ({ 
    label, 
    type = "button",
    variant = "primary", 
    styleType = "contained", 
    size = "medium", 
    disabled = false, 
    fullWidth = false, 
    onClick 
}) => {
  let color: "primary" | "secondary" | "error" | "success" = "primary";
  if (variant === "secondary") color = "secondary";
  if (variant === "danger") color = "error"
  if(variant === "success") color ="success"

  return (
    <MuiButton 
      variant={styleType}
      type={type} 
      color={color}
      size={size}
      disabled={disabled}
      onClick={onClick}
      fullWidth={fullWidth}
    >
      {label}
    </MuiButton>
  );
};

export default Button;