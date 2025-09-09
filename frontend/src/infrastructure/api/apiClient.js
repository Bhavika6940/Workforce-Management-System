import axios from "axios";

const apiClient = axios.create({
    baseURL: "https://localhost:44321"
});

export default apiClient;