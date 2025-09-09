import React from "react";
import { Outlet } from "react-router-dom";
import Navbar from "../components/Navbar/Navbar";
import Sidebar from "../components/Sidebar/Sidebar";
import { Box } from "@mui/material";


const MainLayout =  () => {
    return (
        <Box sx={{display: "flex", height: "100vh" }}>
            {/* Sidebar */}
            <Sidebar />

            <Box sx={{ flex: 1, display: "flex", flexDirection: "column" }}>
                {/* Navbar */}
                <Navbar />

                {/* Main content renders here */}
                <Box component="main" sx={{ p:3, flex: 1, overflow: "auto" }}>
                    <Outlet />
                </Box>
            </Box>
        </Box>
    );
};

export default MainLayout;