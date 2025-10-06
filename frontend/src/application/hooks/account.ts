import { useCallback } from "react";
import { fetchUserProfileByIdUseCase } from "../../domain/usecases/accountUseCase";
import { useAppDispatch } from "../store/hook";

export const useAccountActions = () => {
    const dispatch = useAppDispatch();

    const fetchUserProfile = useCallback(async(id: string) => {
        return await fetchUserProfileByIdUseCase(dispatch, id);
    }, [dispatch]);
        
    return { fetchUserProfile };
}