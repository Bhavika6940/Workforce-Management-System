import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import type { User } from "../../../domain/models/users/User";
import { fetchUsers, createUser, updateUser, deleteUser } from "./userThunk";
import { string } from "zod";

export interface UserState {
    users: User[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    searchTerm: string;
    sortBy: string;
    sortDirection: string;
    success: boolean;
    message: string | null;
    loading: boolean;
    error: boolean;
}

export const initialState: UserState = {
    users: [],
    totalCount: 0,
    pageNumber: 1,
    pageSize: 10,
    searchTerm: '',
    sortBy: 'id',
    sortDirection: 'asc',
    success: false,
    message: null,
    loading: false,
    error: false,
}

const userSlice = createSlice({
    name:"users",
    initialState,
    reducers: {
        setPage(state, action) {
            state.pageNumber = action.payload
        },
        setPageSize(state, action) {
            state.pageSize = action.payload
        },
        setSearchTerm(state, action : PayloadAction<string>) {
            state.searchTerm = action.payload;
        }
    },
    extraReducers: (builder) => {
        builder
        //Fetch
        .addCase(fetchUsers.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchUsers.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;

            const apiData = action.payload.data; 
            state.users = apiData.data;
            state.totalCount = apiData.totalCount;
            state.pageNumber =apiData.pageNumber;
            state.pageSize = apiData.pageSize;
        })
        .addCase(fetchUsers.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Create
        .addCase(createUser.pending, (state) => {
            state.loading = true;
        })
        .addCase(createUser.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.users.push(action.payload);
        })
        .addCase(createUser.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
         //Update
        .addCase(updateUser.pending, (state) => {
            state.loading = true;
        })
        .addCase(updateUser.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            const id = state.users.findIndex((u) => u.id === action.payload.id);
            if(id !== -1) state.users[id] = action.payload
        })
        .addCase(updateUser.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Delete
        .addCase(deleteUser.pending, (state) => {
            state.loading = true;
        })
        .addCase(deleteUser.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.users = state.users.filter((u) => u.id !== action.payload);
        })
        .addCase(deleteUser.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
});

export const { setPage, setPageSize, setSearchTerm } = userSlice.actions;
export default userSlice.reducer;