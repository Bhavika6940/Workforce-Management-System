import { store }from "../../../application/store/store";
import { refreshToken } from "../auth/authService";
import { clearAuth } from "../../../application/features/auth/authSlice";
import { AuthStorage } from "../auth/authStorage";
import type { AxiosInstance } from "axios";


export function setupTokenInterCeptor (api: AxiosInstance)
{
    //Request interceptor
    api.interceptors.request.use((config) => {
        const auth = AuthStorage.load();
        if(auth?.accessToken)
        {
          config.headers.Authorization = `Bearer ${auth.accessToken}`;   
        }
        return config;
    });

    //Response interceptor - handle 401 and refresh
    api.interceptors.response.use(
    (response) => response, 
    async(error) => {
        const originalRequest = error.config;
        
        if(error.response?.status === 401 && !originalRequest._retry) 
        {
            originalRequest._retry = true;

            try 
            {
                const result  = await store.dispatch(refreshToken);
                if(result.refreshToken.meta.requestStatus === "fulfilled") 
                {
                    const newToken = result.refreshToken.payload.accessToken;
                    originalRequest.headers.Authorization = `Bearer ${newToken}`;
                    return api(originalRequest); //retry request with new token
                }
                else
                {
                    store.dispatch(clearAuth());
                    window.location.href = "/login";
                }
            }
            catch 
            {
                store.dispatch(clearAuth());
                window.location.href = "/login";
            }
        }
        return Promise.reject(error);
    });
}