import { createSlice } from "@reduxjs/toolkit";
import {loadMenu } from "./menuThunk"

const menuSlice = createSlice({
    name: "menu",
    initialState: {
        items: [],
        loading: false,
        error: null,
    },
    reducers: {},
    extraReducers: (builder) => {
        builder.addCase(loadMenu.pending, (state) => {
            state.loading = true;
        }).addCase(loadMenu.fulfilled, (state, action) =>{
            state.loading = false;
            state.items = action.payload;
        }).addCase(loadMenu.rejected, (state, action) => {
            state.loading = false;
            state.error = action.error.message;
        })
    }
})

export default menuSlice.reducer;