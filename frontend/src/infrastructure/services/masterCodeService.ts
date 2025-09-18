import apiClient from "../../infrastructure/api/apiClient";
import type { ApiResponse } from "../../domain/shared/apiResponse";
import type { GetMasterCodeDto } from "../../domain/dto/mastercode.dto";

export interface MasterCodeApiParams  {
    codeType: string;
}

export const masterCodeService = {
  getMasterCodes:  async (params: MasterCodeApiParams) : Promise<ApiResponse<GetMasterCodeDto[]>> => {
    const res = await apiClient.get<ApiResponse<GetMasterCodeDto[]>>("/api/masterCode/get", {params});
    return res.data;
  }
}