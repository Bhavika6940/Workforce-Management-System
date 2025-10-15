import { useCallback } from "react";
import {fetchAllFilterApplicantEvaluationUseCase, fetchAllEvaluatedApplicantsUseCase, fetchApplicantEvaluationUseCase, changeApplicantEvaluationUseCase, createApplicantEvaluationUseCase, updateApplicantEvaluationUseCase, deleteApplicantEvaluationUseCase } from "../../domain/usecases/applicantEvaluationUseCase";
import { useAppDispatch } from "../store/hook"
import type { PaginatedApiParams } from "../../domain/shared/apiResponse";

export const useApplicantEvaluationActions = () => {
    const dispatch = useAppDispatch();

    const fetchAllFilterApplicantEvaluations = useCallback(async(
        params: PaginatedApiParams
    ) => {
        return await fetchAllFilterApplicantEvaluationUseCase(dispatch, params);
    },[dispatch]);

    const fetchAllEvaluatedApplicants = useCallback(async() => {
        return await fetchAllEvaluatedApplicantsUseCase(dispatch);
    }, [dispatch]);

    const fetchApplicantEvaluation = useCallback(async(id: string) => {
        return await fetchApplicantEvaluationUseCase(dispatch, id);
    }, [dispatch]);

    const changeApplicantEvaluation = useCallback(async(formData: any) => {
        return await changeApplicantEvaluationUseCase(dispatch, formData);
    },[dispatch]);

    const createApplicantEvaluation = useCallback(async(formData: any) => {
        return await createApplicantEvaluationUseCase(dispatch, formData);
    },[dispatch]);
    
    const updateApplicantEvaluation = useCallback(async(formData: any) => {
        return await updateApplicantEvaluationUseCase(dispatch, formData);
    },[dispatch]);
    
    const deleteApplicantEvaluation = useCallback(async(id: number) => {
        return await deleteApplicantEvaluationUseCase(dispatch, id);
    },[dispatch]);

    return { fetchAllFilterApplicantEvaluations, fetchAllEvaluatedApplicants, fetchApplicantEvaluation, changeApplicantEvaluation, createApplicantEvaluation, updateApplicantEvaluation, deleteApplicantEvaluation,  };
}