import { createAsyncThunk } from "@reduxjs/toolkit";
import type { GetUserDto } from "../../../domain/dto/user.dto";
import type { ApiResponse } from "../../../domain/shared/apiResponse";
import { accountService } from "../../../infrastructure/services/accountService";

export const fetchUserProfile = createAsyncThunk<ApiResponse<GetUserDto>, string>(
    "accounts/fetch",
    async (id, {rejectWithValue}) => {
        try {
           return await accountService.getProfileByUserId(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);