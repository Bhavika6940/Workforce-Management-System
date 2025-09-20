import React, { useState } from "react";
import { Outlet } from "react-router-dom";
import Navbar from "../components/common/navbar/Navbar";
import Sidebar from "../components/common/sidebar/Sidebar";
import { Box } from "@mui/material";
import Snackbar from "../components/common/snackbar/Snackbar";
import { useAppDispatch, useAppSelector } from "../../application/store/hook";
import { hideSnackbar } from "../../application/features/snackbar/snackbarSlice";

const MainLayout: React.FC = () => {
    
    const { open, message, severity } = useAppSelector((state) => state.snackbar);
    const dispatch = useAppDispatch();

    const [openDrawer, setOpenDrawer] = useState(false);
    const handleToggleDrawer = () => {
        setOpenDrawer((prev) => !prev);
    };

    return (
        <Box sx={{display: "flex", height: "100vh" }}>
            <Box sx={{ flex: 1, display: "flex", flexDirection: "column" }}>
                {/* Navbar & Sidebar*/}
                <Navbar onToggleDrawer={handleToggleDrawer} />
                <Sidebar open={openDrawer} onClose={handleToggleDrawer} />
                
                {/* Main content renders here */}
                <Box component="main" 
                    sx={{ 
                        flex: 1, 
                        overflow: "auto",
                        position: "relative",
                        maxWidth: "100vw",     // Prevents overflow beyond viewport
                        zIndex: 1,
                    }}
                >
                    <Outlet />
                </Box>
                
                {/* Overlay when drawer is open */}
                {openDrawer && (
                <Box
                    sx={{
                        position: "absolute",
                        top: 64, 
                        left: 0,
                        width: "100%",
                        height: "100%",
                        backgroundColor: "rgba(0, 0, 0, 0.6)",
                        zIndex: 2,
                        pointerEvents: "none"
                    }}
                />)}

                <Snackbar
                    open={open}
                    message={message}
                    severity={severity}
                    onClose={() => dispatch(hideSnackbar())}
                />
            </Box>
        </Box>
    );
};

export default MainLayout;