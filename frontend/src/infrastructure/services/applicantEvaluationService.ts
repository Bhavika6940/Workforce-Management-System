import api from "../../infrastructure/api/apiClient";
import type { GetAllApplicantEvaluationsDto, GetApplicantEvaluationDto, CreateApplicantEvaluationDto, EditApplicantEvaluationDto, GetAllEvaluatedApplicants, ChnageApplicantEvaluationStatusDto } from "../../domain/dto/applicantEvaluation.dto";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../domain/shared/apiResponse";

export const applicantEvaluationService = {
    async getAllFilterApplicantEvaluations(params: PaginatedApiParams) : Promise<ApiResponse<PaginatedResponse<GetAllApplicantEvaluationsDto>>> {
        const res = await api.get<ApiResponse<PaginatedResponse<GetAllApplicantEvaluationsDto>>>("/api/applicantEvaluation/get", {params});
        return res.data;
    },

    async getAllEvaluatedApplicants() : Promise<ApiResponse<GetAllEvaluatedApplicants[]>> {
        const res = await api.get<ApiResponse<GetAllEvaluatedApplicants[]>>("/api/applicantevaluation/get/all/evaluated/job-applicant");
        return res.data;
    },

    async getApplicantEvaluation(id: string) : Promise<ApiResponse<GetApplicantEvaluationDto>> {
        const res = await api.get<ApiResponse<GetApplicantEvaluationDto>>(`/api/applicantEvaluation/get/${id}`);
        return res.data;
    },

    async changeApplicantEvaluation(dto: ChnageApplicantEvaluationStatusDto) : Promise<ApiResponse<number>> {
        const res = await api.put<ApiResponse<number>>("/api/applicantEvaluation/set-status", dto);
        return res.data;
    },

    async createApplicantEvaluation(dto: CreateApplicantEvaluationDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/applicantEvaluation/assign", dto);
        return res.data;
    },

    async updateApplicantEvaluation(dto: EditApplicantEvaluationDto) : Promise<ApiResponse<number>> {
        const res = await api.put<ApiResponse<number>>("/api/applicantEvaluation/update", dto);
        return res.data;
    },

    async deleteApplicantEvaluation(id: number) : Promise<ApiResponse<number>> {
        const res = await api.delete<ApiResponse<number>>(`/api/applicantEvaluation/delete/${id}`);
        return res.data;
    }
};