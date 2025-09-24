import { createAsyncThunk } from "@reduxjs/toolkit";
import { masterCodeService } from "../../../infrastructure/services/masterCodeService";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../../domain/shared/apiResponse";
import type { CreateMasterCodeDto, GetAllMasterCodesDto, GetMasterCodeDto, EditMasterCodeDto, GetMasterCodeTypesDto } from "../../../domain/dto/masterCode.dto";

export const fetchAllMasterCodes = createAsyncThunk<ApiResponse<PaginatedResponse<GetAllMasterCodesDto>>, PaginatedApiParams>(
    "masterCodes/fetchAll",
    async (params, {rejectWithValue}) => {
        try {
            return await masterCodeService.getMasterCodes(params);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const fetchAllCodeTypesMasterCodes = createAsyncThunk<ApiResponse<string[]>, void>(
    "masterCodes/fetchAllCodeTypes",
    async (_, {rejectWithValue}) => {
        try {
            return await masterCodeService.getAllMasterCodeTypes();
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const fetchTypesMasterCodes = createAsyncThunk<ApiResponse<GetMasterCodeTypesDto[]>, string>(
    "masterCodes/fetchTypes",
    async (codeType, {rejectWithValue}) => {
        try {
            return await masterCodeService.getMasterCodeTypes(codeType);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const fetchMasterCode = createAsyncThunk<ApiResponse<GetMasterCodeDto>, string>(
    "masterCodes/fetchSingle",
    async (id, {rejectWithValue}) => {
        try {
           return await masterCodeService.getMasterCode(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const createMasterCode = createAsyncThunk<ApiResponse<number>, CreateMasterCodeDto>(
    "masterCodes/create",
    async (dto: CreateMasterCodeDto, {rejectWithValue}) => {
        try {
            return await masterCodeService.createMasterCode(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const updateMasterCode = createAsyncThunk<ApiResponse<number>, EditMasterCodeDto>(
    "masterCodes/edit",
    async (dto: EditMasterCodeDto, {rejectWithValue}) => {
        try {
            return await masterCodeService.updateMasterCode(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const deleteMasterCode = createAsyncThunk<ApiResponse<number>, number>(
    "masterCodes/delete",
    async (id: number, {rejectWithValue}) => {
        try {
            return  await masterCodeService.deleteMasterCode(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);