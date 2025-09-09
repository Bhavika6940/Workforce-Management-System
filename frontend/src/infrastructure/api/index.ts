import apiClient from "./apiClient";
import { setupTokenInterCeptor } from "../services/interceptors/tokenInterceptor";


setupTokenInterCeptor(apiClient);

export default apiClient;