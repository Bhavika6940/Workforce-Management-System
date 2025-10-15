import { useCallback } from "react";
import {fetchAllFilterMasterCodeUseCase, fetchAllCodeTypeMasterCodeUseCase, fetchCodeTypeMasterCodesUseCase, fetchMasterCodeUseCase, createMasterCodeUseCase, updateMasterCodeUseCase, deleteMasterCodeUseCase } from "../../domain/usecases/mastercodeUseCase";
import { useAppDispatch } from "../store/hook"
import type { PaginatedApiParams } from "../../domain/shared/apiResponse";

export const useMasterCodeActions = () => {
    const dispatch = useAppDispatch();

    const fetchAllFilterMasterCodes = useCallback(async(
        params: PaginatedApiParams
    ) => {
        return await fetchAllFilterMasterCodeUseCase(dispatch, params);
    },[dispatch]);

    const fetchAllCodeTypeMasterCodes = useCallback(async() => {
        return await fetchAllCodeTypeMasterCodeUseCase(dispatch);
    }, [dispatch]);

    const fetchCodeTypeMasterCode = useCallback(async(type: string[]) => {
        return await fetchCodeTypeMasterCodesUseCase(dispatch, type);
    }, [dispatch]);

    const fetchMasterCode = useCallback(async(id: string) => {
        return await fetchMasterCodeUseCase(dispatch, id);
    }, [dispatch]);

    const createMasterCode = useCallback(async(formData: any) => {
        return await createMasterCodeUseCase(dispatch, formData);
    },[dispatch]);
    
    const updateMasterCode = useCallback(async(formData: any) => {
        return await updateMasterCodeUseCase(dispatch, formData);
    },[dispatch]);
    
    const deleteMasterCode = useCallback(async(id: number) => {
        return await deleteMasterCodeUseCase(dispatch, id);
    },[dispatch]);

    return { fetchAllFilterMasterCodes, fetchAllCodeTypeMasterCodes, fetchCodeTypeMasterCode, fetchMasterCode, createMasterCode, updateMasterCode, deleteMasterCode,  };
}