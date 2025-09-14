import { clearAuth } from "../../application/features/auth/authSlice";
import { store } from "../../application/store/store";
import { AuthStorage } from "../storage/authStorage";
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

    api.interceptors.response.use(
    (response) => response, 
    async(error) => {
        // const status = error.response?.status;
        // const message = error.response.data || 'Something went wrong';
        // if (status === 401) {
        //     console.log("session loggout out...");
        //     store.dispatch(clearAuth());
        // }
        //return Promise.reject({ status, message });
        return Promise.reject(error.response.data);
    });
}