import { createAsyncThunk } from "@reduxjs/toolkit";
import { userService } from "../../../infrastructure/services/userService";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../../domain/shared/apiResponse";
import type { CreateUserDto, GetAllUsersDto, GetUserDto, UpdateUserDto } from "../../../domain/dto/users/UserDto";

export const fetchAllUsers = createAsyncThunk<ApiResponse<PaginatedResponse<GetAllUsersDto>>, PaginatedApiParams>(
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

export const fetchUser = createAsyncThunk<ApiResponse<GetUserDto>, string>(
    "users/fetchSingle",
    async (id, {rejectWithValue}) => {
        try {
           return await userService.getUser(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const createUser = createAsyncThunk<ApiResponse<number>, CreateUserDto>(
    "users/create",
    async (dto: CreateUserDto, {rejectWithValue}) => {
        try {
            return await userService.createUser(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const updateUser = createAsyncThunk<ApiResponse<number>, UpdateUserDto>(
    "users/update",
    async (dto: UpdateUserDto, {rejectWithValue}) => {
        try {
            return await userService.updateUser(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const deleteUser = createAsyncThunk<ApiResponse<number>, number>(
    "users/delete",
    async (id: number, {rejectWithValue}) => {
        try {
            return  await userService.deleteUser(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);