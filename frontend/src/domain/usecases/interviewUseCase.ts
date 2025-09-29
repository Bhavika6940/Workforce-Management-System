import { fetchAllFilterInterviews, fetchAllInterviews, fetchInterview, addInterviewFeedback, createInterview, deleteInterview, updateInterview } from "../../application/features/interview/interviewThunk";
import { interviewAddSchema, interviewEditSchema, interviewFeedbackSchema, type InterviewAddFormData, type InterviewEditFormData, type InterviewFeedbackFormData } from "../../domain/validations/interviewSchema";
import type { CreateInterviewDto, EditInterviewDto, InterviewFeedbackDto, RequestInterviewScheduleDto } from "../dto/interview.dto";
import type { PaginatedApiParams } from "../shared/apiResponse";

export const fetchAllFilterInterviewUseCase = async (dispatch: any,
      params: PaginatedApiParams
  ) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllFilterInterviews(params));
    if (fetchInterview.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fecth interview by id" };
}

export const fetchAllInterviewUseCase = async (dispatch: any) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllInterviews());
    if (fetchInterview.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fecth interview by id" };
}

export const fetchInterviewUseCase = async (dispatch: any, dto: RequestInterviewScheduleDto) => {
    //Dispatch thunk
    const result = await dispatch(fetchInterview(dto));
    if (fetchInterview.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fecth interview by id" };
}

export const addInterviewFeedbackUseCase  = async (dispatch: any, data: InterviewFeedbackFormData) => {
    //Validate Form
    const formResult = interviewFeedbackSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const payload : InterviewFeedbackDto = { ...data, rating: Number(data.rating) }
    const result = await dispatch(addInterviewFeedback(payload));
    if (addInterviewFeedback.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to update interview feedback" };
}

export const createInterviewUseCase  = async (dispatch: any, data: InterviewAddFormData) => {
   //Validate Form
    const formResult = interviewAddSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const payload: CreateInterviewDto = { 
      ...data, 
      interviewStart: data.interviewStart.toISOString(),
      interviewEnd: data.interviewEnd.toISOString() 
    }
    const result = await dispatch(createInterview(payload));
    if (createInterview.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to create interview" };
}

export const updateInterviewUseCase = async (dispatch: any, data: InterviewEditFormData) => {
    if (data.interviewEnd <= data.interviewStart) {
        return { success: false, error: true, message: "End date must be after start date" };
    }

   //Validate Form
    const formResult = interviewEditSchema.safeParse(data)
    if(!formResult.success) {
      return { success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const payload: EditInterviewDto = { 
      ...data,
      interviewStart: data.interviewStart.toISOString(),
      interviewEnd: data.interviewEnd.toISOString()  
    }
    const result = await dispatch(updateInterview(payload));
    if (updateInterview.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to update interview" };
}

export const deleteInterviewUseCase = async (dispatch: any, id: number) => {
    //Dispatch thunk
    const result = await dispatch(deleteInterview(id));
    if (deleteInterview.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to delete interview" };
}