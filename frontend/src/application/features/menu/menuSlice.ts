import { createSlice } from "@reduxjs/toolkit";
import { loadMenu } from "./menuThunk"
import type { Menu } from "../../../domain/models/Menu/Menu";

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
        builder.addCase(loadMenu.pending, (state) => {
            state.loading = true;
        }).addCase(loadMenu.fulfilled, (state, action) =>{
            state.loading = false;
            state.menus = action.payload;
        }).addCase(loadMenu.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
})

export default menuSlice.reducer;