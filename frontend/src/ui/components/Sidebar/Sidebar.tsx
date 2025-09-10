import React, { useEffect } from "react";
import {  Drawer, CircularProgress, Typography } from "@mui/material";
import MenuItem from "./MenuItem";
import { loadMenu } from "../../../application/features/menu/menuThunk";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";

const Sidebar = () => {
    const dispatch = useAppDispatch();

    const { menus, loading, error } = useAppSelector((state) => state.menu);

    useEffect(() => {
        dispatch(loadMenu());
    }, [dispatch]);

    return (
       <Drawer variant="permanent">
        {loading && <CircularProgress />}
        {error && <Typography color="error">{error}</Typography>}
        {menus.map((menu) => (
            <MenuItem key={menu.id} item={menu}/>
        ))}
       </Drawer>
    )
};

export default Sidebar;