import React, { useEffect } from 'react';
import { Drawer,  IconButton, Typography, Box, List } from '@mui/material';
import MenuItem from './MenuItem';
import { useAppDispatch, useAppSelector } from '../../../../application/store/hook';
import ChevronLeftIcon from '@mui/icons-material/ChevronLeft';
import { fetchMenus } from '../../../../application/features/menu/menuThunk';
import CircularLoader from '../circularLoader/CircularLoader';

const drawerWidth = 240;

interface SidebarProps {
  open: boolean;
  onClose: () => void;
}

const Sidebar: React.FC<SidebarProps> = ({ open, onClose }) => {
  const dispatch = useAppDispatch();
  const { menus, loading, error, message } = useAppSelector((state) => state.menu);

  useEffect(() => {
    dispatch(fetchMenus());
  }, [dispatch]);

  return (
    <Drawer
      variant="persistent"
      anchor="left"
      open={open}
      sx={{
        width: drawerWidth,
        flexShrink: 0,
        '& .MuiDrawer-paper': {
          width: drawerWidth,
          boxSizing: 'border-box',
        },
      }}
    >
      <Box sx={{ overflow: 'auto', textAlign: "right" }}>
        <IconButton onClick={onClose}>
            <ChevronLeftIcon />
        </IconButton>
        <List>
         {loading && <CircularLoader />}
         {error && <Typography color="error">{message}</Typography>}
         {menus.map((menu) => (
             <MenuItem key={menu.id} item={menu}/>
         ))}
        </List>
      </Box>
     
    </Drawer>
  );
};

export default Sidebar;