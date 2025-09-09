import React from "react";
import { Modal as MuiModal, Box, Typography, IconButton, Paper } from "@mui/material";
import CloseIcon from "@mui/icons-material/Close"
import PropTypes from "prop-types";

const Modal = ({ isOpen, onClose, title, children, footer }) => {
    return (
        <MuiModal open={isOpen} onClose={onClose}>
            <Paper sx={{ width: { xs: "90%", sm: 400 }, maxHeight: "80vh", overflowY: "auto" }}>
                <Box display="flex" justifyContent="space-between" alignItems="center">
                    <Typography variant="h6">{title}</Typography>
                    <IconButton onClick={onClose}>
                        <CloseIcon />
                    </IconButton>
                </Box>
                <Box mt={2}>{children}</Box>
                { footer && <Box mt={3}>{footer}</Box> }
            </Paper>
        </MuiModal>
    );
};

Modal.propTypes = {
    isOpen: PropTypes.bool.isRequired,
    onClose: PropTypes.func.isRequired,
    title: PropTypes.string.isRequired,
    children: PropTypes.node,
    footer: PropTypes.node
}

export default Modal;