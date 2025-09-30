import { fetchAllFilterJobs, fetchAllJobCodes, fetchJob, createJob, deleteJob, updateJob, setJobStatus } from "../../application/features/job/jobThunk";
import { jobAddSchema, jobEditSchema, jobSetStatusSchema, type JobAddFormData, type JobEditFormData, type JobSetStatusFormData } from "../../domain/validations/jobSchema";
import type { CreateJobDto, EditJobDto } from "../dto/job.dto";
import type { PaginatedApiParams } from "../shared/apiResponse";

export const fetchAllFilterJobUseCase = async (dispatch: any,
      params: PaginatedApiParams
  ) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllFilterJobs(params));
    if (fetchAllFilterJobs.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch job by id" };
}

export const fetchAllJobCodeUseCase = async (dispatch: any) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllJobCodes());
    if (fetchAllJobCodes.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch all job codes" };
}

export const fetchJobUseCase = async (dispatch: any, id: string) => {
    //Dispatch thunk
    const result = await dispatch(fetchJob(id));
    if (fetchJob.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch job by id" };
}

export const createJobUseCase  = async (dispatch: any, data: JobAddFormData) => {
   //Validate Form
    const formResult = jobAddSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const payload : CreateJobDto = {
        ...data,
        salary: Number(data.salary)
    }
    const result = await dispatch(createJob(payload));
    if (createJob.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to create job" };
}

export const updateJobUseCase = async (dispatch: any, data: JobEditFormData) => {
   //Validate Form
    const formResult = jobEditSchema.safeParse(data);
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const payload : EditJobDto = {
        ...data,
        salary: Number(data.salary)
    }
    const result = await dispatch(updateJob(payload));
    if (updateJob.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to update job" };
}

export const deleteJobUseCase = async (dispatch: any, id: number) => {
    //Dispatch thunk
    const result = await dispatch(deleteJob(id));
    if (deleteJob.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to delete job" };
}

export const setJobStatusUseCase = async (dispatch: any, data: JobSetStatusFormData) => {
   //Validate Form
   console.log(data);
    const formResult = jobSetStatusSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    // // const payload : SetJobStatusDto = {
    // //     ...data,
    // //     statusId: Number(data.statusId), 
    // // };
    const result = await dispatch(setJobStatus(data));
    if (setJobStatus.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to set job status" };
}