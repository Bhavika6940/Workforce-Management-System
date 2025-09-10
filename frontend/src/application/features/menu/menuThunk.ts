import { createAsyncThunk } from "@reduxjs/toolkit";
import { fetchMenu } from "../../../domain/usecases/fetchMenu";

export const loadMenu = createAsyncThunk("menu/load", async () => {
    return await fetchMenu();
});