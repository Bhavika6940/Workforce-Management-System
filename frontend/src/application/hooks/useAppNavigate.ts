import { useCallback } from "react";
import { useAppDispatch } from "../store/hook";
import { startLoading, stopLoading } from "../features/loading/loadingSlice";
import { useNavigate } from "react-router-dom";

export const useAppNavigate = () => {
    const navigate = useNavigate();
    const disptach = useAppDispatch();

    const appNavigate = useCallback(
        (path: string) => {
            disptach(startLoading());
            navigate(path);

            //Stop Loading after small delay for UX
            setTimeout(() => disptach(stopLoading()), 200);
        },
        [navigate, disptach]
    );

    return { appNavigate };
}