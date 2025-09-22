import { createSlice } from "@reduxjs/toolkit";
import { fetchAllRoles, createRole, updateRole, deleteRole, fetchRole } from "./roleThunk";
import type { GetAllRolesDto, GetRoleDto } from "../../../domain/dto/role.dto";

export interface RoleState {
    roles: GetAllRolesDto[];
    selectedRole: GetRoleDto | null;
    selectedId: number;
    success: boolean;
    message: string | null;
    loading: boolean;
    error: boolean;
}

export const initialState: RoleState = {
    roles: [],
    selectedRole: null,
    selectedId: 0,
    success: false,
    message: null,
    loading: false,
    error: false,
}

const roleSlice = createSlice({
    name:"roles",
    initialState,
    reducers: {
        clearSelectedRole(state) {
            state.selectedRole = null;
        } 
    },
    extraReducers: (builder) => {
        builder
        //Fetch All
        .addCase(fetchAllRoles.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchAllRoles.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.roles = action.payload.data;
        })
        .addCase(fetchAllRoles.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch Single
        .addCase(fetchRole.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchRole.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedRole = action.payload.data;
        })
        .addCase(fetchRole.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Create
        .addCase(createRole.pending, (state) => {
            state.loading = true;
        })
        .addCase(createRole.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(createRole.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
         //Update
        .addCase(updateRole.pending, (state) => {
            state.loading = true;
        })
        .addCase(updateRole.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(updateRole.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Delete
        .addCase(deleteRole.pending, (state) => {
            state.loading = true;
        })
        .addCase(deleteRole.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(deleteRole.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
});

export const { clearSelectedRole } = roleSlice.actions;
export default roleSlice.reducer;