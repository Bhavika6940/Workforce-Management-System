import { useCallback } from "react";
import { fetchAllFilterUserUseCase,  fetchAllUserUseCase, fetchUserUseCase, createUserUseCase, deleteUserUseCase, updateUserUseCase } from "../../domain/usecases/userUseCase";
import { useAppDispatch } from "../store/hook"
import type { PaginatedApiParams } from "../../domain/shared/apiResponse";

export const useUserActions = () => {
    const dispatch = useAppDispatch();

    const fetchAllFilterUsers = useCallback(async(
       params: PaginatedApiParams
    ) => {
        return await fetchAllFilterUserUseCase(dispatch, params);
    },[dispatch]);

    const fetchAllUsers = useCallback(async() => {
        return await fetchAllUserUseCase(dispatch);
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

    return {  fetchAllFilterUsers, fetchAllUsers, fetchUser, createUser, updateUser, deleteUser,  };
}