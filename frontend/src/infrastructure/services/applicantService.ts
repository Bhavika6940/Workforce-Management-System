import api from "../../infrastructure/api/apiClient";
import type { GetAllApplicantsDto, GetApplicantDto, CreateApplicantDto, EditApplicantDto } from "../../domain/dto/applicant.dto";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../domain/shared/apiResponse";

export const applicantService = {
    async getApplicants(params: PaginatedApiParams) : Promise<ApiResponse<PaginatedResponse<GetAllApplicantsDto>>> {
        const res = await api.get<ApiResponse<PaginatedResponse<GetAllApplicantsDto>>>("/api/applicant/get", {params});
        return res.data;
    },

      async getApplicant(id: string) : Promise<ApiResponse<GetApplicantDto>> {
        const res = await api.get<ApiResponse<GetApplicantDto>>(`/api/applicant/get/${id}`);
        return res.data;
    },

    async createApplicant(dto: CreateApplicantDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/applicant/add", dto);
        return res.data;
    },

    async updateApplicant(dto: EditApplicantDto) : Promise<ApiResponse<number>> {
        const res = await api.put<ApiResponse<number>>("/api/applicant/update", dto);
        return res.data;
    },

    async deleteApplicant(id: number) : Promise<ApiResponse<number>> {
        const res = await api.delete<ApiResponse<number>>(`/api/applicant/delete/${id}`);
        return res.data;
    }
};