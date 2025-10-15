import { fetchAllFilterMasterCodes, fetchAllCodeTypeMasterCodes, fetchCodeTypeMasterCodes, fetchMasterCode, createMasterCode, deleteMasterCode, updateMasterCode } from "../../application/features/masterCode/masterCodeThunk";
import { masterCodeAddSchema, masterCodeEditSchema, type MasterCodeAddFormData, type MasterCodeEditFormData } from "../../domain/validations/masterCodeSchema";
import type { PaginatedApiParams } from "../shared/apiResponse";

export const fetchAllFilterMasterCodeUseCase = async (dispatch: any,
      params: PaginatedApiParams
  ) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllFilterMasterCodes(params));
    if (fetchAllFilterMasterCodes.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch all filter master codes" };
}

export const fetchAllCodeTypeMasterCodeUseCase = async (dispatch: any) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllCodeTypeMasterCodes());
    if (fetchAllCodeTypeMasterCodes.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch all code types of master code" };
}

export const fetchCodeTypeMasterCodesUseCase = async (dispatch: any, type: string[]) => {
    //Dispatch thunk
    const result = await dispatch(fetchCodeTypeMasterCodes(type));
    if (fetchCodeTypeMasterCodes.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch code types of master codes" };
}

export const fetchMasterCodeUseCase = async (dispatch: any, id: string) => {
    //Dispatch thunk
    const result = await dispatch(fetchMasterCode(id));
    if (fetchMasterCode.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch masterCode by id" };
}

export const createMasterCodeUseCase  = async (dispatch: any, data: MasterCodeAddFormData) => {
   //Validate Form
    const formResult = masterCodeAddSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const result = await dispatch(createMasterCode(data));
    if (createMasterCode.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to create masterCode" };
}

export const updateMasterCodeUseCase = async (dispatch: any, data: MasterCodeEditFormData) => {
   //Validate Form
    const formResult = masterCodeEditSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const result = await dispatch(updateMasterCode(data));
    if (updateMasterCode.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to update masterCode" };
}

export const deleteMasterCodeUseCase = async (dispatch: any, id: number) => {
    //Dispatch thunk
    const result = await dispatch(deleteMasterCode(id));
    if (deleteMasterCode.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to delete masterCode" };
}