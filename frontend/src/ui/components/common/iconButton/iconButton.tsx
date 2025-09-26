import React from 'react';
import * as MuiIcons from '@mui/icons-material';
import type { SxProps, Theme } from '@mui/material';

export interface IconButtonProps {
  iconName?: keyof typeof MuiIcons;
  sx?: SxProps<Theme>;
  fontSize?: 'inherit' | 'small' | 'medium' | 'large';
}

const IconButton: React.FC<IconButtonProps> = ({
  iconName,
  sx,
  fontSize = 'medium',
}) => {
  if (!iconName) return null;

  const IconComponent = MuiIcons[iconName];

  // Only pass props if they are defined
  const props: {
    sx?: SxProps<Theme>;
    fontSize?: 'inherit' | 'small' | 'medium' | 'large';
  } = {};

  if (sx !== undefined) props.sx = sx;
  if (fontSize !== undefined) props.fontSize = fontSize;

  return IconComponent ? <IconComponent {...props} /> : null;
};

export default IconButton;



// import React from "react";
// import { IconButton as MuiIconButton, Tooltip } from "@mui/material";

// export interface IconActionButtonProps {
//     icon: React.ReactNode;
//     onClick?: () => void;
//     title?: string;
//     disabled?: boolean;
//     size?: "small" | "medium" | "large";
//     color?: 'inherit' | 'default' | 'primary' | 'secondary' | 'error' | 'info' | 'success' | 'warning';
// }

// const IconButton : React.FC<IconActionButtonProps> =({
//     icon,
//     onClick,
//     title,
//     disabled = false,
//     size = "small",
//     color = "primary"
// }) => {
//     const button = (
//         <MuiIconButton onClick={onClick} size={size} disabled color={color}>{icon}</MuiIconButton>
//     );

//     return title ? <Tooltip title={title}>{button}</Tooltip> : button;
// }

// export default IconButton;