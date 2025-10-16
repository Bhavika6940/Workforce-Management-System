import { useCallback } from "react";
import { fetchAllFilterApplicantUseCase, fetchAllApplicantUseCase, fetchApplicantUseCase, linkApplicantUseCase, changeApplicantStatusUseCase, trackApplicantUseCase, createApplicantUseCase,  updateApplicantUseCase, deleteApplicantUseCase } from "../../domain/usecases/applicantUseCase";
import { useAppDispatch } from "../store/hook"
import type { PaginatedApiParams } from "../../domain/shared/apiResponse";

export const useApplicantActions = () => {
    const dispatch = useAppDispatch();

    const fetchAllFilterApplicants = useCallback(async(
       params: PaginatedApiParams
    ) => {
        return await fetchAllFilterApplicantUseCase(dispatch, params);
    },[dispatch]);

    const fetchAllApplicantCodes = useCallback(async() => {
        return await fetchAllApplicantUseCase(dispatch);
    }, [dispatch]);

    const fetchApplicant = useCallback(async(id: string) => {
        return await fetchApplicantUseCase(dispatch, id);
    }, [dispatch]);

    const linkApplicant = useCallback(async(formData: any) => {
        return await linkApplicantUseCase(dispatch, formData);
    },[dispatch]);

    const changeApplicantStatus = useCallback(async(formData: any) => {
        return await changeApplicantStatusUseCase(dispatch, formData);
    },[dispatch]);

    const trackApplicant = useCallback(async(id: number) => {
        return await trackApplicantUseCase(dispatch, id);
    },[dispatch]);

    const createApplicant = useCallback(async(formData: any) => {
        return await createApplicantUseCase(dispatch, formData);
    },[dispatch]);
    
    const updateApplicant = useCallback(async(formData: any) => {
        return await updateApplicantUseCase(dispatch, formData);
    },[dispatch]);
    
    const deleteApplicant = useCallback(async(id: number) => {
        return await deleteApplicantUseCase(dispatch, id);
    },[dispatch]);

    return { fetchAllFilterApplicants, fetchAllApplicantCodes, fetchApplicant, linkApplicant, changeApplicantStatus, trackApplicant, createApplicant, updateApplicant, deleteApplicant };
}