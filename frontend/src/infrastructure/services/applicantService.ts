import api from "../../infrastructure/api/apiClient";
import type { GetAllFilterApplicantsDto, GetApplicantDto, EditApplicantDto, LinkApplicantDto, TrackApplicantDto, GetAllApplicantsDto, GetAllLinkedJobApplicantsDto, ChangeApplicantStatusDto } from "../../domain/dto/applicant.dto";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../domain/shared/apiResponse";

export const applicantService = {
    async getAllFilterApplicants(params: PaginatedApiParams) : Promise<ApiResponse<PaginatedResponse<GetAllFilterApplicantsDto>>> {
        const res = await api.get<ApiResponse<PaginatedResponse<GetAllFilterApplicantsDto>>>("/api/applicant/get", {params});
        return res.data;
    },
    
    async getAllApplicants() : Promise<ApiResponse<GetAllApplicantsDto[]>> {
        const res = await api.get<ApiResponse<GetAllApplicantsDto[]>>("/api/applicant/get/all");
        return res.data;
    },

    async getAllLinkedJobApplicants() : Promise<ApiResponse<GetAllLinkedJobApplicantsDto[]>> {
        const res = await api.get<ApiResponse<GetAllLinkedJobApplicantsDto[]>>("/api/applicant/get/all/link/job-applicant");
        return res.data;
    },

    async getApplicant(id: string) : Promise<ApiResponse<GetApplicantDto>> {
        const res = await api.get<ApiResponse<GetApplicantDto>>(`/api/applicant/get/${id}`);
        return res.data;
    },

    async linkApplicant(dto: LinkApplicantDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/applicant/link-applicant", dto);
        return res.data;
    },

    async changeApplicantStatus(dto: ChangeApplicantStatusDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/applicant/set-status", dto);
        return res.data;
    },

    async trackApplicant(id: string) : Promise<ApiResponse<TrackApplicantDto>> {
        const res = await api.get<ApiResponse<TrackApplicantDto>>(`/api/applicant/track-applicant/${id}`);
        return res.data;
    },

    async createApplicant(data: FormData) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/applicant/add", data);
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