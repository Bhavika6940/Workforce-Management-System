import api from "../../infrastructure/api/apiClient";
import type { GetAllFilterInterviewsDto, GetInterviewDto, CreateInterviewDto, EditInterviewDto, GetAllInterviewsDto, RequestInterviewScheduleDto, InterviewFeedbackDto } from "../../domain/dto/interview.dto";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../domain/shared/apiResponse";

export const interviewService = {
    async getAllFilterInterviews(params: PaginatedApiParams) : Promise<ApiResponse<PaginatedResponse<GetAllFilterInterviewsDto>>> {
        const res = await api.get<ApiResponse<PaginatedResponse<GetAllFilterInterviewsDto>>>("/api/interviewschedule/all/get", {params});
        return res.data;
    },

    async getAllInterviews() : Promise<ApiResponse<GetAllInterviewsDto[]>> {
        const res = await api.get<ApiResponse<GetAllInterviewsDto[]>>("/api/interviewschedule/get/all");
        return res.data;
    },

    async getInterview(params: RequestInterviewScheduleDto) : Promise<ApiResponse<GetInterviewDto>> {
        const res = await api.post<ApiResponse<GetInterviewDto>>("/api/interviewschedule/get", params);
        return res.data;
    },

    async addInterviewFeedback(dto: InterviewFeedbackDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/interviewschedule/add/feedback", dto);
        return res.data;
    },

    async createInterview(dto: CreateInterviewDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/interviewschedule/add", dto);
        return res.data;
    },

    async updateInterview(dto: EditInterviewDto) : Promise<ApiResponse<number>> {
        const res = await api.put<ApiResponse<number>>("/api/interviewschedule/update", dto);
        return res.data;
    },

    async deleteInterview(id: number) : Promise<ApiResponse<number>> {
        const res = await api.delete<ApiResponse<number>>(`/api/interviewschedule/delete/${id}`);
        return res.data;
    }
};