import { createAsyncThunk } from "@reduxjs/toolkit";
import type { ApiResponse } from "../../../domain/shared/apiResponse";
import { masterCodeService, type MasterCodeApiParams } from "../../../infrastructure/services/masterCodeService";
import type { GetMasterCodeDto } from "../../../domain/dto/mastercode.dto";

export const fetchMasterCodes = createAsyncThunk<ApiResponse<GetMasterCodeDto[]>, MasterCodeApiParams>(
    "masterCodes/fetchGroup",
    async (params, {rejectWithValue}) => {
        try {
            return await masterCodeService.getMasterCodes(params);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);