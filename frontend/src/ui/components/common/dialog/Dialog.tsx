import React from 'react';
import {
  Dialog as MuiDialog,
  DialogTitle,
  DialogContent,
  DialogContentText,
  DialogActions,
} from '@mui/material';
import Button from '../button/Button';

interface DialogProps {
  open: boolean;
  title: string;
  description?: string; 
  content?: React.ReactNode;
  actions?: React.ReactNode;
  disabled?: boolean;
  onClose: () => void;
  onConfirm: () => void;
}

const Dialog: React.FC<DialogProps> = ({ 
    open, 
    title, 
    description,  
    content, 
    disabled = false, 
    onClose, 
    onConfirm }) => {
  return (
    <MuiDialog open={open} onClose={onClose} maxWidth="xs" fullWidth>
      <DialogTitle>{title}</DialogTitle>
      <DialogContent>
        <DialogContentText>
          {description}
        </DialogContentText>
        {content}
      </DialogContent>
      <DialogActions>
        <Button label="Cancel" variant="primary" onClick={onClose} styleType="outlined" />
        <Button label="Confirm" variant="primary" onClick={onConfirm} styleType="contained"  disabled={disabled} />
      </DialogActions>
    </MuiDialog>
  );
};

export default Dialog;
