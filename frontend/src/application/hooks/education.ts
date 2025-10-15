import { useCallback } from "react";
import { fetchByApplicantIdUseCase, fetchEducationUseCase, createEducationUseCase, deleteEducationUseCase, updateEducationUseCase } from "../../domain/usecases/educationUseCase";
import { useAppDispatch } from "../store/hook"

export const useEducationActions = () => {
    const dispatch = useAppDispatch();

    const fetchByApplicantId = useCallback(async(id: string) => {
        return await fetchByApplicantIdUseCase(dispatch, id);
    }, [dispatch]);

    const fetchEducation = useCallback(async(id: string) => {
        return await fetchEducationUseCase(dispatch, id);
    }, [dispatch]);

    const createEducation = useCallback(async(formData: any) => {
        return await createEducationUseCase(dispatch, formData);
    },[dispatch]);
    
    const updateEducation = useCallback(async(formData: any) => {
        return await updateEducationUseCase(dispatch, formData);
    },[dispatch]);
    
    const deleteEducation = useCallback(async(id: number) => {
        return await deleteEducationUseCase(dispatch, id);
    },[dispatch]);

    return { fetchByApplicantId, fetchEducation, createEducation, updateEducation, deleteEducation,  };
}