import { useCallback } from "react";
import {fetchAllRoleUseCase, fetchRoleUseCase, createRoleUseCase, deleteRoleUseCase, updateRoleUseCase } from "../../domain/usecases/roleUseCase";
import { useAppDispatch } from "../store/hook"

export const useRoleActions = () => {
    const dispatch = useAppDispatch();

    const fetchAllRoles = useCallback(async() => {
        return await fetchAllRoleUseCase(dispatch);
    }, [dispatch]);

    const fetchRole = useCallback(async(id: string) => {
        return await fetchRoleUseCase(dispatch, id);
    }, [dispatch]);

    const createRole = useCallback(async(formData: any) => {
        return await createRoleUseCase(dispatch, formData);
    },[dispatch]);
    
    const updateRole = useCallback(async(formData: any) => {
        return await updateRoleUseCase(dispatch, formData);
    },[dispatch]);
    
    const deleteRole = useCallback(async(id: number) => {
        return await deleteRoleUseCase(dispatch, id);
    },[dispatch]);

    return { fetchAllRoles, fetchRole, createRole, updateRole, deleteRole,  };
}