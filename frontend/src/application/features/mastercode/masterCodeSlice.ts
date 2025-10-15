import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import { fetchAllFilterMasterCodes, createMasterCode, updateMasterCode, deleteMasterCode, fetchMasterCode, fetchCodeTypeMasterCodes, fetchAllCodeTypeMasterCodes } from "../masterCode/masterCodeThunk";
import type { GetAllMasterCodesDto, GetMasterCodeDto, GetMasterCodeTypesDto } from "../../../domain/dto/masterCode.dto";

export interface MasterCodeState {
    masterCodes: GetAllMasterCodesDto[];
    masterCodeTypes: GetMasterCodeTypesDto | null;
    masterCodeAllTypes : string[];
    selectedMasterCode: GetMasterCodeDto | null;
    selectedId: number;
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

export const initialState: MasterCodeState = {
    masterCodes: [],
    masterCodeTypes: null,
    masterCodeAllTypes: [],
    selectedMasterCode: null,
    selectedId: 0,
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

const masterCodeSlice = createSlice({
    name:"masterCodes",
    initialState,
    reducers: {
        setPageNumber(state, action: PayloadAction<number>) {
            state.pageNumber = action.payload
        },
        setPageSize(state, action) {
            state.pageSize = action.payload
        },
        setSearchTerm(state, action : PayloadAction<string>) {
            state.searchTerm = action.payload;
        },
        clearSelectedMasterCode(state) {
            state.selectedMasterCode = null;
        } 
    },
    extraReducers: (builder) => {
        builder
        //Fetch All
        .addCase(fetchAllFilterMasterCodes.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchAllFilterMasterCodes.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;

            const apiData = action.payload.data; 
            state.masterCodes = apiData.data;
            state.totalCount = apiData.totalCount;
            state.pageNumber =apiData.pageNumber;
            state.pageSize = apiData.pageSize;
        })
        .addCase(fetchAllFilterMasterCodes.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch Types Group 
        .addCase(fetchCodeTypeMasterCodes.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchCodeTypeMasterCodes.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.masterCodeTypes = action.payload.data;
        })
        .addCase(fetchCodeTypeMasterCodes.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch All Types  
        .addCase(fetchAllCodeTypeMasterCodes.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchAllCodeTypeMasterCodes.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.masterCodeAllTypes = action.payload.data;
        })
        .addCase(fetchAllCodeTypeMasterCodes.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch Single
        .addCase(fetchMasterCode.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchMasterCode.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedMasterCode = action.payload.data;
        })
        .addCase(fetchMasterCode.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Create
        .addCase(createMasterCode.pending, (state) => {
            state.loading = true;
        })
        .addCase(createMasterCode.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(createMasterCode.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
         //Update
        .addCase(updateMasterCode.pending, (state) => {
            state.loading = true;
        })
        .addCase(updateMasterCode.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(updateMasterCode.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Delete
        .addCase(deleteMasterCode.pending, (state) => {
            state.loading = true;
        })
        .addCase(deleteMasterCode.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(deleteMasterCode.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
});

export const { setPageNumber, setPageSize, setSearchTerm, clearSelectedMasterCode } = masterCodeSlice.actions;
export default masterCodeSlice.reducer;