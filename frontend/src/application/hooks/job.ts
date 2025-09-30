import { useCallback } from "react";
import { fetchAllFilterJobUseCase,  fetchAllJobCodeUseCase, fetchJobUseCase, createJobUseCase, deleteJobUseCase, updateJobUseCase, setJobStatusUseCase } from "../../domain/usecases/jobUseCase";
import { useAppDispatch } from "../store/hook"
import type { PaginatedApiParams } from "../../domain/shared/apiResponse";

export const useJobActions = () => {
    const dispatch = useAppDispatch();

    const fetchAllFilterJobs = useCallback(async(
       params: PaginatedApiParams
    ) => {
        return await fetchAllFilterJobUseCase(dispatch, params);
    },[dispatch]);

    const fetchAllJobCodes = useCallback(async() => {
        return await fetchAllJobCodeUseCase(dispatch);
    }, [dispatch]);

    const fetchJob = useCallback(async(id: string) => {
        return await fetchJobUseCase(dispatch, id);
    }, [dispatch]);

    const createJob = useCallback(async(formData: any) => {
        return await createJobUseCase(dispatch, formData);
    },[dispatch]);
    
    const updateJob = useCallback(async(formData: any) => {
        return await updateJobUseCase(dispatch, formData);
    },[dispatch]);
    
    const deleteJob = useCallback(async(id: number) => {
        return await deleteJobUseCase(dispatch, id);
    },[dispatch]);

    const setJobStatus = useCallback(async(formData: any) => {
        return await setJobStatusUseCase(dispatch, formData);
    },[dispatch]);
    

    return { fetchAllFilterJobs, fetchAllJobCodes, fetchJob, createJob, updateJob, deleteJob, setJobStatus};
}