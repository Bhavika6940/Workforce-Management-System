import React, { useState } from "react";
import { Outlet } from "react-router-dom";
import Navbar from "../components/common/navbar/Navbar";
import Sidebar from "../components/common/sidebar/Sidebar";
import { Box } from "@mui/material";

const MainLayout: React.FC<{ children: React.ReactNode }> = ({ children }) => {

    const [open, setOpen] = useState(true);
    const handleToggleDrawer = () => {
        setOpen((prev) => !prev);
    };

    return (
        <Box sx={{display: "flex", height: "100vh" }}>
            <Box sx={{ flex: 1, display: "flex", flexDirection: "column" }}>
                {/* Navbar & Sidebar*/}
                <Navbar onToggleDrawer={handleToggleDrawer} />
                <Sidebar open={open} onClose={handleToggleDrawer} />
                
                {/* Main content renders here */}
                <Box component="main" sx={{ p:1, flex: 1, overflow: "auto" }}>
                    <Outlet />
                </Box>
            </Box>
        </Box>
    );
};

export default MainLayout;