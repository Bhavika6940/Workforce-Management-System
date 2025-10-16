import { fetchAllFilterApplicantEvaluations, fetchAllEvaluatedApplicants, fetchApplicantEvaluation, createApplicantEvaluation, deleteApplicantEvaluation, updateApplicantEvaluation, changeApplicantEvaluation } from "../../application/features/applicantEvaluation/applicantEvaluationThunk";
import { applicantEvaluationAddSchema, applicantEvaluationChangeStatusSchema, applicantEvaluationEditSchema, type ApplicantEvaluationAddFormData, type ApplicantEvaluationChangeStatusFormData, type ApplicantEvaluationEditFormData } from "../../domain/validations/applicantEvaluationSchema";
import type { ChnageApplicantEvaluationStatusDto } from "../dto/applicantEvaluation.dto";
import type { PaginatedApiParams } from "../shared/apiResponse";

export const fetchAllFilterApplicantEvaluationUseCase = async (dispatch: any,
      params: PaginatedApiParams
  ) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllFilterApplicantEvaluations(params));
    if (fetchAllFilterApplicantEvaluations.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch all filter master codes" };
}

export const fetchAllEvaluatedApplicantsUseCase = async (dispatch: any) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllEvaluatedApplicants());
    if (fetchAllEvaluatedApplicants.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch all code types of master code" };
}

export const fetchApplicantEvaluationUseCase = async (dispatch: any, id: string) => {
    //Dispatch thunk
    const result = await dispatch(fetchApplicantEvaluation(id));
    if (fetchApplicantEvaluation.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch applicantEvaluation by id" };
}

export const changeApplicantEvaluationUseCase = async (dispatch: any, data: ApplicantEvaluationChangeStatusFormData) => {
   //Validate Form
    const formResult = applicantEvaluationChangeStatusSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const payload : ChnageApplicantEvaluationStatusDto = {
      ...data,
      rejectionReason: data.rejectionReason ?? ''
    }
    const result = await dispatch(changeApplicantEvaluation(payload));
    if (changeApplicantEvaluation.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to update applicantEvaluation" };
}

export const createApplicantEvaluationUseCase  = async (dispatch: any, data: ApplicantEvaluationAddFormData) => {
   //Validate Form
    const formResult = applicantEvaluationAddSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const result = await dispatch(createApplicantEvaluation(data));
    if (createApplicantEvaluation.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to create applicantEvaluation" };
}

export const updateApplicantEvaluationUseCase = async (dispatch: any, data: ApplicantEvaluationEditFormData) => {
   //Validate Form
    const formResult = applicantEvaluationEditSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const result = await dispatch(updateApplicantEvaluation(data));
    if (updateApplicantEvaluation.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to update applicantEvaluation" };
}

export const deleteApplicantEvaluationUseCase = async (dispatch: any, id: number) => {
    //Dispatch thunk
    const result = await dispatch(deleteApplicantEvaluation(id));
    if (deleteApplicantEvaluation.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to delete applicantEvaluation" };
}