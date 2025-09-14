import { createAsyncThunk } from "@reduxjs/toolkit";
import { userService } from "../../../infrastructure/services/userService";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../../domain/shared/apiResponse";
import type { CreateUserDto, UpdateuserDto } from "../../../domain/dto/users/UserDto";
import type { User } from "../../../domain/models/users/User";

export const fetchUsers = createAsyncThunk<ApiResponse<PaginatedResponse<User>>, PaginatedApiParams>(
    "users/fetchAll",
    async (params, {rejectWithValue}) => {
        try {
            return await userService.getUsers(params);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const createUser = createAsyncThunk<User, CreateUserDto>(
    "users/create",
    async (dto, {rejectWithValue}) => {
        try {
            return await userService.createUser(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const updateUser = createAsyncThunk<User, UpdateuserDto>(
    "users/update",
    async (dto, {rejectWithValue}) => {
        try {
            return await userService.updateUser(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const deleteUser = createAsyncThunk<number, number>(
    "users/delete",
    async (id, {rejectWithValue}) => {
        try {
            await userService.deleteUser(id);
            return id;
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);