import { createAsyncThunk } from "@reduxjs/toolkit";
import type { GetDashboardDto } from "../../../domain/dto/dashboard.dto";
import type { ApiResponse } from "../../../domain/shared/apiResponse";
import { dashbardService } from "../../../infrastructure/services/dashboardService";

export const fetchDashboard = createAsyncThunk<ApiResponse<GetDashboardDto>>(
    "users/fetchDashboard",
    async (_, {rejectWithValue}) => {
        try {
           return await dashbardService.getDashbaord();
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);