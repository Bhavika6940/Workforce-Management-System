import axios from "axios";

const BASE_API_URL = process.env.REACT_APP_API_URL; 
if (!BASE_API_URL) throw new Error("REACT_APP_API_URL is not defined in environment variables");

const apiClient = axios.create({
    baseURL: BASE_API_URL
});

export default apiClient;