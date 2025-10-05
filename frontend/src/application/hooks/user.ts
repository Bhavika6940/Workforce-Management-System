import { useCallback } from "react";
import { fetchAllFilterUserUseCase,  fetchUsersByRolesUseCase, fetchUserUseCase, createUserUseCase, deleteUserUseCase, updateUserUseCase } from "../../domain/usecases/userUseCase";
import { useAppDispatch } from "../store/hook"
import type { PaginatedApiParams } from "../../domain/shared/apiResponse";

export const useUserActions = () => {
    const dispatch = useAppDispatch();

    const fetchAllFilterUsers = useCallback(async(
       params: PaginatedApiParams
    ) => {
        return await fetchAllFilterUserUseCase(dispatch, params);
    },[dispatch]);

    const fetchUsersByRoles = useCallback(async(roleNames: string[]) => {
        return await fetchUsersByRolesUseCase(dispatch, roleNames);
    }, [dispatch]);

    const fetchUser = useCallback(async(id: string) => {
        return await fetchUserUseCase(dispatch, id);
    }, [dispatch]);

    const createUser = useCallback(async(formData: any) => {
        return await createUserUseCase(dispatch, formData);
    },[dispatch]);
    
    const updateUser = useCallback(async(formData: any) => {
        return await updateUserUseCase(dispatch, formData);
    },[dispatch]);
    
    const deleteUser = useCallback(async(id: number) => {
        return await deleteUserUseCase(dispatch, id);
    },[dispatch]);

    return {  fetchAllFilterUsers, fetchUsersByRoles, fetchUser, createUser, updateUser, deleteUser,  };
}