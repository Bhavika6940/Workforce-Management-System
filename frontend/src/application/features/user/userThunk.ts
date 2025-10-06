import { createAsyncThunk } from "@reduxjs/toolkit";
import { userService } from "../../../infrastructure/services/userService";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../../domain/shared/apiResponse";
import type { CreateUserDto, GetAllFilterUsersDto, GetUserDto, EditUserDto, GetAllUsersDto } from "../../../domain/dto/user.dto";

export const fetchAllFilterUsers = createAsyncThunk<ApiResponse<PaginatedResponse<GetAllFilterUsersDto>>, PaginatedApiParams>(
    "users/fetchAllFilterUsers",
    async (params, {rejectWithValue}) => {
        try {
            return await userService.getAllFilterUsers(params);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const fetchUsersByRoles = createAsyncThunk<ApiResponse<GetAllUsersDto[]>, string[]>(
    "users/fetchUsersByRoles",
    async (roleNames, {rejectWithValue}) => {
        try {
           return await userService.getUsersByRoles(roleNames);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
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
            return rejectWithValue(error.message.message);    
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
            return rejectWithValue(error.message.message);    
        }
    }
);

export const updateUser = createAsyncThunk<ApiResponse<number>, EditUserDto>(
    "users/edit",
    async (dto: EditUserDto, {rejectWithValue}) => {
        try {
            return await userService.updateUser(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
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
            return rejectWithValue(error.message.message);    
        }
    }
);