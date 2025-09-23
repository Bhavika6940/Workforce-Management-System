import React, { useState } from "react";
import { List, ListItemIcon, ListItemText, Collapse, ListItemButton, Link } from "@mui/material";
import { ExpandLess, ExpandMore } from "@mui/icons-material";
import type { GetMenuDto } from "../../../../domain/dto/menu.dto";
import IconButton from "../iconButton/iconButton";

interface MenuProps {
    item : GetMenuDto;
}

const MenuItem: React.FC<MenuProps> = ({ item }) => {
    const [open, setOpen] = useState(false);
    const hasChildren = item.childMenus && item.childMenus.length > 0;

    const handleClick = () => {
        if(hasChildren) setOpen(!open);
    };
    
    return (
    <>
        <ListItemButton 
            component={item.route && !hasChildren ? Link : "button"}
            {...(item.route && !hasChildren ? { href : item.route} : {})}
            onClick={handleClick}
            sx={{ py: 0.5, px: 2 }}
        >
            <ListItemIcon sx={{ minWidth: 36 }}>
                <IconButton iconName={item.icon as any} fontSize="medium" />
            </ListItemIcon>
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