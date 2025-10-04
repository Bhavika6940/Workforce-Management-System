import { useCallback } from "react";
import { useAppDispatch } from "../store/hook";
import { fetchPermissionsUseCase } from "../../domain/usecases/permissionUseCase";

export const usePermissionActions = () => {
    const dispatch = useAppDispatch();

    const fetchPermissions = useCallback(async() => {
        return await fetchPermissionsUseCase(dispatch);
    }, [dispatch]);

    return { fetchPermissions }
}