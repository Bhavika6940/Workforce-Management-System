import React, { useState } from 'react';
import {
  AppBar,
  Toolbar,
  Typography,
  IconButton,
  Avatar,
  Menu,
  MenuItem,
  Box,
} from '@mui/material';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { clearAuth } from "../../../application/features/auth/authSlice";
import { useNavigate } from "react-router-dom";
import AccountCircleRoundedIcon from '@mui/icons-material/AccountCircleRounded';
import MenuIcon from '@mui/icons-material/Menu';

interface NavbarProps {
  onToggleDrawer: () => void;
}

const Navbar: React.FC<NavbarProps> = ({ onToggleDrawer }) => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const user = useAppSelector((state) => state.auth.user);

  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null);
  const open = Boolean(anchorEl);

  const handleMenuOpen = (event: React.MouseEvent<HTMLElement>) => {
    setAnchorEl(event.currentTarget);
  };

  const handleMenuClose = () => {
    setAnchorEl(null);
  };

  const handleLogout = () => {
        dispatch(clearAuth());
        navigate("/login");
  };

  return (
    <AppBar position="static" color="primary">
      <Toolbar>
       <IconButton
          color="inherit"
          aria-label="open drawer"
          edge="start"
          onClick={onToggleDrawer}
          sx={{ mr: 2 }}
        >
          <MenuIcon />
        </IconButton>

        <Typography variant="h6" sx={{ flexGrow: 1 }}>
          Job Portal
        </Typography>

        {user && (
          <Box>
            <IconButton onClick={handleMenuOpen} size="large" sx={{ p: 0 }}>
              {user.profilePictureUrl ? (
                <Avatar
                  alt={user.username || ''}
                  src={user.profilePictureUrl}
                  sx={{ width: 40, height: 40 }}
                />
              ) : (
                <AccountCircleRoundedIcon sx={{ fontSize: 40, color: 'white' }} />
              )}
            </IconButton>
            <Menu
              anchorEl={anchorEl}
              open={open}
              onClose={handleMenuClose}
              anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
              transformOrigin={{ vertical: 'top', horizontal: 'right' }}
            >
                
              <MenuItem onClick={handleMenuClose}>Profile</MenuItem>
              <MenuItem onClick={handleMenuClose}>My Account</MenuItem>
              <MenuItem onClick={handleLogout}>Logout</MenuItem>
            </Menu>
          </Box>
        )}
      </Toolbar>
    </AppBar>
  );
};

export default Navbar;
