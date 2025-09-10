import React from "react";
import { AppBar, Toolbar, Typography, Box, Button } from "@mui/material";
import { useDispatch, useSelector } from "react-redux";
//import { useTheme } from "@mui/material/styles";
import Logout from "../Auth/Logout/Logout";

const Navbar = () => {
    const dispatch = useDispatch();
    const { user } = useSelector((state) => state.auth);
    //const theme = useTheme();
    
    const handleLogout = () => {
       dispatch(Logout());
    }

    return(
    <AppBar position="static" color="primary">
        <Toolbar>
            {/* Left - Logo/Title */}
            <Typography variant="h6" sx={{ flexGrow: 1 }}>
                Job Portal
            </Typography>

            {/* Right - Username, Role Logout */}
            { user && (
              <Box display="flex" alignItems="center" gap={2}>
               <Typography variant="body1">
                    {user.username} ({user.role})
               </Typography>
                <Button variant="contained" color="secondary" onClick={handleLogout}>
                    Logout
                </Button>
              </Box>
            )}
        </Toolbar>
    </AppBar>
    );
};

export default Navbar;