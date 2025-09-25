import type { Dispatch } from "@reduxjs/toolkit";
import { startLoading, stopLoading } from "../../application/features/loading/loadingSlice"


export const withLoading = async<T>(dispatch: Dispatch, fn: () => Promise<T>) => {
    try {
        dispatch(startLoading());
        const result = await fn();
        return result;
    }
    finally {
        dispatch(stopLoading());
    }
};