import api from "../../infrastructure/api/apiClient";
import type { GetEducationDto, CreateEducationDto, EditEducationDto } from "../../domain/dto/education.dto";
import type { ApiResponse } from "../../domain/shared/apiResponse";

export const educationService = {
    async getByApplicantId(id: string) : Promise<ApiResponse<GetEducationDto[]>> {
        const res = await api.get<ApiResponse<GetEducationDto[]>>(`/api/education/get/applicant/${id}`);
        return res.data;
    },

    async getEducation(id: string) : Promise<ApiResponse<GetEducationDto>> {
        const res = await api.get<ApiResponse<GetEducationDto>>(`/api/education/get/${id}`);
        return res.data;
    },

    async createEducation(dto: CreateEducationDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/education/add", dto);
        return res.data;
    },

    async updateEducation(dto: EditEducationDto) : Promise<ApiResponse<number>> {
        const res = await api.put<ApiResponse<number>>("/api/education/update", dto);
        return res.data;
    },

    async deleteEducation(id: number) : Promise<ApiResponse<number>> {
        const res = await api.delete<ApiResponse<number>>(`/api/education/delete/${id}`);
        return res.data;
    }
};