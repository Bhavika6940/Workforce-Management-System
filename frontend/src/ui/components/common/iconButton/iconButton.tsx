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