import React, { useState } from "react";
import { List, ListItemIcon, ListItemText, Collapse, ListItemButton } from "@mui/material";
import { ExpandLess, ExpandMore } from "@mui/icons-material";
import { Link } from "@mui/material";
import { Menu } from "../../../domain/models/Menu/Menu";
import * as MuiIcons from "@mui/icons-material";

interface MenuProps {
    item : Menu;
}

const MenuItem: React.FC<MenuProps> = ({ item }) => {
    const [open, setOpen] = useState(false);
    const hasChildren = item.childMenus && item.childMenus.length > 0;

    const handleClick = () => {
        if(hasChildren) setOpen(!open);
    };

    const renderIcon = (iconName) => {
        const Icon = MuiIcons[iconName];
        return Icon ? <Icon/> : null;
    };
    
    return (
    <>
        <ListItemButton 
            component={item.route && !hasChildren ? Link : "button"}
            {...(item.route && !hasChildren ? {to : item.route} : {})}
            onClick={handleClick}
            sx={{ pl: hasChildren ? 2 : 0 }}
        >
            <ListItemIcon>{renderIcon(item.icon)}</ListItemIcon>
            <ListItemText primary={item.title} />
            {hasChildren ? (open ? <ExpandLess /> : <ExpandMore />) : null}
        </ListItemButton>    

        {hasChildren && (
            <Collapse in={open} timeout="auto" unmountOnExit>
                <List component="div" disablePadding>
                    {item.childMenus!.map((child) => ( 
                        <MenuItem key={child.id} item={child} />
                    ))}
                </List>
            </Collapse>
        )}
    </>
    );
};

export default MenuItem;