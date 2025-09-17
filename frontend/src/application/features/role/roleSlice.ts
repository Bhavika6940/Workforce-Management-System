import { createSlice } from "@reduxjs/toolkit";
import { fetchRoles } from "./roleThunk"
import type { GetRoleDto } from "../../../domain/dto/role.dto";

export interface RoleState {
  roles: GetRoleDto[];
  loading: boolean;
  error: boolean;
  message: string | null;
}

const initialState: RoleState = {
  roles: [],
  loading: false,
  error: false,
  message: null
};

const roleSlice = createSlice({
    name: "role",
    initialState,
    reducers: {},
    extraReducers: (builder) => {
        builder.addCase(fetchRoles.pending, (state) => {
            state.loading = true;
        }).addCase(fetchRoles.fulfilled, (state, action) => {
            state.loading = false;
            state.roles = action.payload.data;
        }).addCase(fetchRoles.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
        })
    }
});

export default roleSlice.reducer;