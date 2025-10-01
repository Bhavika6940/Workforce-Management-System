import api from "../../infrastructure/api/apiClient";
import type { GetAllJobsDto, GetJobDto, CreateJobDto, EditJobDto, SetJobStatusDto, JobCodesDto } from "../../domain/dto/job.dto";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../domain/shared/apiResponse";

export const jobService = {
    async getAllFilterJobs(params: PaginatedApiParams) : Promise<ApiResponse<PaginatedResponse<GetAllJobsDto>>> {
        const res = await api.get<ApiResponse<PaginatedResponse<GetAllJobsDto>>>("/api/job/get", {params});
        return res.data;
    },

    async getAllJobCodes() : Promise<ApiResponse<JobCodesDto[]>> {
        const res = await api.get<ApiResponse<JobCodesDto[]>>("/api/job/get/all");
        return res.data;
    },
    
    async getJob(id: string) : Promise<ApiResponse<GetJobDto>> {
        const res = await api.get<ApiResponse<GetJobDto>>(`/api/job/get/${id}`);
        return res.data;
    },

    async createJob(dto: CreateJobDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/job/add", dto);
        return res.data;
    },

    async updateJob(dto: EditJobDto) : Promise<ApiResponse<number>> {
        const res = await api.put<ApiResponse<number>>("/api/job/update", dto);
        return res.data;
    },

    async deleteJob(id: number) : Promise<ApiResponse<number>> {
        const res = await api.delete<ApiResponse<number>>(`/api/job/delete/${id}`);
        return res.data;
    },

    async setJobStatus(dto: SetJobStatusDto) : Promise<ApiResponse<number>> {
        const res = await api.patch<ApiResponse<number>>("/api/job/set-status", dto);
        return res.data;
    },

};