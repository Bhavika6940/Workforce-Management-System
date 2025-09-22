import React from 'react';
import { Snackbar as MuiSnackbar, Alert, type AlertColor } from '@mui/material';

export interface SnackbarProps {
  open: boolean;
  message: string;
  severity?: AlertColor; // 'success' | 'info' | 'warning' | 'error'
  autoHideDuration?: number;
  onClose: () => void;
}

const Snackbar: React.FC<SnackbarProps> = ({
  open,
  message,
  severity = 'success',
  autoHideDuration = 5000,
  onClose,
}) => {
  return (
    <MuiSnackbar
      open={open}
      autoHideDuration={autoHideDuration}
      onClose={onClose}
      anchorOrigin={{ vertical: 'bottom', horizontal: 'center' }}
    >
      <Alert onClose={onClose} severity={severity} variant="filled">
        {message}
      </Alert>
    </MuiSnackbar>
  );
};

export default Snackbar;