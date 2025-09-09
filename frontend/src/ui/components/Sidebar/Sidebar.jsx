import React, { useState, useEffect } from "react";
import { Drawer, List, ListItem, ListItemIcon, ListItemText, Collapse, IconButton } from "@mui/material";
import { ExpandLess, ExpandMore } from "@mui/icons-material";
import * as MuiIcons from "@mui/icons-material";
import { useDispatch, useSelector } from "react-redux";
import { loadMenu } from "../../../application/features/menu/menuThunk"; 
import { useNavigate, useLocation } from "react-router-dom";


const Sidebar = () => {
    const dispatch = useDispatch();
    const { items } = useSelector((state) => state.menu);
    const [open, setOpen] = useState(true);
    const [expanded, setExpanded] = useState({});
    const navigate = useNavigate();
    const location = useLocation();

    useEffect(() => {
        dispatch(loadMenu());
    }, [dispatch]);

    const toggleExpand = (index) => {
        setExpanded((prev) => ({...prev, [index]: !prev[index]}))
    };

    const renderIcon = (iconName) => {
        const Icon = MuiIcons[iconName];
        return Icon ? <Icon/> : null;
    };

    return (
        <Drawer variant="permanent" open={open}>
            <IconButton onClick={() => setOpen(!open)}>
                {open ? <ExpandLess /> : <ExpandMore />}
            </IconButton>
            <List>
                {items.map((menu, index) => (
                    <React.Fragment key={index}>
                        <ListItem 
                            button 
                            selected={location.pathname === menu.route}
                            onClick={() => menu.childMenus.length > 0 
                                ? toggleExpand(index) 
                                : navigate(menu.route)}
                        >
                            <ListItemIcon>{renderIcon(menu.icon)}</ListItemIcon>
                            <ListItemText primary={menu.title} />
                            {menu.childMenus.length > 0 && (expanded[index] ? <ExpandLess /> : <ExpandMore />)}
                        </ListItem>
                        {menu.childMenus.length > 0 && (
                            <Collapse in={expanded[index]} timeout="auto" unmountOnExit>
                                <List component="div" disablePadding>
                                    {menu.childMenus.map((child, cIndex) => (
                                        <ListItem 
                                            button
                                            key={cIndex}
                                            selected={location.pathname === child.route}
                                            onClick={() => navigate(child.route)}
                                            sx={{ pl: 4 }}
                                        >
                                            <ListItemIcon>{renderIcon(child.icon)}</ListItemIcon>
                                            <ListItemText primary={child.title}/>
                                        </ListItem>
                                    ))}
                                </List>
                            </Collapse>
                        )}
                    </React.Fragment>
                ))}
            </List>
        </Drawer>
    )
};

export default Sidebar;