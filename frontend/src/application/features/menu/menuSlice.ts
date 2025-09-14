import { createSlice } from "@reduxjs/toolkit";
import { fetchMenus } from "./menuThunk"
import type { Menu } from "../../../domain/models/menu/Menu";

export interface MenuState {
  menus: Menu[];
  loading: boolean;
  error: boolean;
  message: string | null;
}

const initialState: MenuState = {
  menus: [],
  loading: false,
  error: false,
  message: null
};

const menuSlice = createSlice({
    name: "menu",
    initialState,
    reducers: {},
    extraReducers: (builder) => {
        builder.addCase(fetchMenus.pending, (state) => {
            state.loading = true;
        }).addCase(fetchMenus.fulfilled, (state, action) => {
            state.loading = false;
            state.menus = action.payload.data;
        }).addCase(fetchMenus.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
})

export default menuSlice.reducer;