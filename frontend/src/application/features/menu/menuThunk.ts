import { createAsyncThunk } from "@reduxjs/toolkit";
import { fetchMenuUseCase } from "../../../domain/usecases/menu/fetchMenuUseCase";

export const loadMenu = createAsyncThunk("menu/load", async () => {
    return await fetchMenuUseCase();
});