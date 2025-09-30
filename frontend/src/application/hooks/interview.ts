import { useCallback } from "react";
import { fetchAllFilterInterviewUseCase,  fetchAllInterviewUseCase, fetchInterviewUseCase, addInterviewFeedbackUseCase, createInterviewUseCase, deleteInterviewUseCase, updateInterviewUseCase } from "../../domain/usecases/interviewUseCase";
import { useAppDispatch } from "../store/hook"
import type { PaginatedApiParams } from "../../domain/shared/apiResponse";

export const useInterviewActions = () => {
    const dispatch = useAppDispatch();

    const fetchAllFilterInterviews = useCallback(async(
       params: PaginatedApiParams
    ) => {
        return await fetchAllFilterInterviewUseCase(dispatch, params);
    },[dispatch]);

    const fetchAllInterviews = useCallback(async() => {
        return await fetchAllInterviewUseCase(dispatch);
    }, [dispatch]);

    const fetchInterview = useCallback(async(formdata: any) => {
        return await fetchInterviewUseCase(dispatch, formdata);
    }, [dispatch]);

    const addInterviewFeedback = useCallback(async(formData: any) => {
        return await addInterviewFeedbackUseCase(dispatch, formData);
    },[dispatch]);

    const createInterview = useCallback(async(formData: any) => {
        return await createInterviewUseCase(dispatch, formData);
    },[dispatch]);
    
    const updateInterview = useCallback(async(formData: any) => {
        return await updateInterviewUseCase(dispatch, formData);
    },[dispatch]);
    
    const deleteInterview = useCallback(async(id: number) => {
        return await deleteInterviewUseCase(dispatch, id);
    },[dispatch]);

    return {  fetchAllFilterInterviews, fetchAllInterviews, fetchInterview, addInterviewFeedback, createInterview, updateInterview, deleteInterview,  };
}