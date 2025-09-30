import React from "react";
import { Modal as MuiModal, Box, Typography, IconButton, Paper } from "@mui/material";
import CloseIcon from "@mui/icons-material/Close"

export interface ModalProps {
  isOpen: boolean;
  onClose: () => void;
  onConfirm?: () => void;
  title: string;
  footer?: React.ReactNode;
  children?: React.ReactNode;
}

const Modal : React.FC<ModalProps> = ({ 
    isOpen, 
    onClose, 
    title, 
    children, 
    footer 
}) => {
    return (
        <MuiModal open={isOpen} onClose={onClose}>
            <Paper sx={{ p: 1, width: { xs: "80%", sm: 400 }, maxHeight: "80vh", overflowY: "auto" }}>
                <Box display="flex" justifyContent="space-between" alignItems="center" sx={{ px: 2 }}>
                    <Typography variant="h6" color="text.secondary">{title}</Typography>
                    <IconButton onClick={onClose}>
                        <CloseIcon />
                    </IconButton>
                </Box>
                <Box sx={{ px: 2 }}>
                    {children}
                </Box>
                { footer && 
                <Box mt={1}>
                    {footer}
                </Box> 
                }
            </Paper>
        </MuiModal>
    );
};

export default Modal;