import { useAppDispatch, useAppSelector } from "../store/hook";
import { usePermissionActions } from "./permission";
import { useEffect } from "react";

export function useAuthorization () {
    const dispatch = useAppDispatch();
    const { fetchPermissions } = usePermissionActions();
    const { permissions } = useAppSelector((state) => state.permission);

    useEffect(() => {
        fetchPermissions(); 
    }, [dispatch, fetchPermissions]);

    const hasPermissions = (perm: string): boolean => {
        if(!permissions) return false;

        return permissions.some(p => p.toLowerCase() === perm.toLowerCase());
    };

    return { hasPermissions, permissions };
}