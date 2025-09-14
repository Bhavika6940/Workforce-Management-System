import React, { useState } from "react";
import { List, ListItemIcon, ListItemText, Collapse, ListItemButton } from "@mui/material";
import { ExpandLess, ExpandMore } from "@mui/icons-material";
import { Link } from "@mui/material";
import type { Menu } from "../../../../domain/models/menu/Menu";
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

    const renderIcon = (iconName? : string) => {
        const Icon = MuiIcons[iconName as keyof typeof MuiIcons];
        return Icon ? <Icon/> : null;
    };
    
    return (
    <>
        <ListItemButton 
            component={item.route && !hasChildren ? Link : "button"}
            {...(item.route && !hasChildren ? {to : item.route} : {})}
            onClick={handleClick}
            sx={{ py: 0.5, px: 2 }}
        >
            <ListItemIcon sx={{ minWidth: 36 }}>{renderIcon(item.icon)}</ListItemIcon>
            <ListItemText primary={item.title} sx={{ minWidth: 36 }} />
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