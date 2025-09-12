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
        return Promise.reject(error.response.data);
    });
}