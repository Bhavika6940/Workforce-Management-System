import { useCallback } from "react";
import { fetchDashboardUseCase } from "../../domain/usecases/dashboardUseCase";
import { useAppDispatch } from "../store/hook";

export const useDashbaordActions = () => {
    const dispatch = useAppDispatch();

    const fetchDashboard = useCallback(async() => {
        return await fetchDashboardUseCase(dispatch);
    }, [dispatch]);
    
    return { fetchDashboard };
}