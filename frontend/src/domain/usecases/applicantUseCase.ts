import { fetchAllFilterApplicants, fetchAllApplicant, fetchApplicant, linkApplicant, changeApplicantStatus, trackApplicant, createApplicant, updateApplicant, deleteApplicant } from "../../application/features/applicant/applicantThunk";
import { applicantAddSchema, applicantChangeStatusSchema, applicantEditSchema, applicantLinkSchema, type ApplicantAddFormData, type ApplicantChangeStatusFormData, type ApplicantEditFormData, type ApplicantLinkFormData } from "../../domain/validations/applicantSchema";
import type { EditApplicantDto } from "../dto/applicant.dto";
import type { PaginatedApiParams } from "../shared/apiResponse";

export const fetchAllFilterApplicantUseCase = async (dispatch: any,
      params: PaginatedApiParams
  ) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllFilterApplicants(params));
    if (fetchAllFilterApplicants.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch applicant by id" };
}

export const fetchAllApplicantUseCase = async (dispatch: any) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllApplicant());
    if (fetchAllApplicant.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch all applicant codes" };
}

export const fetchApplicantUseCase = async (dispatch: any, id: string) => {
    //Dispatch thunk
    const result = await dispatch(fetchApplicant(id));
    if (fetchApplicant.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch applicant by id" };
}

export const linkApplicantUseCase = async (dispatch: any, data: ApplicantLinkFormData) => {
   //Validate Form
    const formResult = applicantLinkSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const result = await dispatch(linkApplicant(data));
    if (linkApplicant.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to set applicant status" };
}

export const changeApplicantStatusUseCase = async (dispatch: any, data: ApplicantChangeStatusFormData) => {
   //Validate Form
    const formResult = applicantChangeStatusSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const result = await dispatch(changeApplicantStatus(data));
    if (changeApplicantStatus.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to set applicant status" };
}

export const trackApplicantUseCase = async (dispatch: any, id: number) => {
    //Dispatch thunk
    const result = await dispatch(trackApplicant(String(id)));
    if (trackApplicant.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to set applicant status" };
}

export const createApplicantUseCase  = async (dispatch: any, data: ApplicantAddFormData) => {
   //Validate Form
    const formResult = applicantAddSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const formData = new FormData();
    formData.append("firstName", data.firstName);
    formData.append("middleName", data.middleName ?? '');
    formData.append("lastName", data.lastName);
    formData.append("email", data.email);
    formData.append("phone", data.phone);
    formData.append("alternatePhone", data.alternatePhone ?? '');
    formData.append("dob", data.dob.toISOString());
    formData.append("pan", data.pan);
    formData.append("identificationId", String(data.identificationId));
    formData.append("identificationNumber", String(data.identificationNumber));
    formData.append("addressLine1", data.addressLine1);
    formData.append("addressLine2", data.addressLine2 ?? '');
    formData.append("cityId", String(data.cityId));
    formData.append("otherCity", data.otherCity ?? '');
    formData.append("pinCode", data.pinCode);
    formData.append("stateId", String(data.stateId));
    formData.append("otherState", data.otherState ?? '');
    formData.append("countryId", String(data.countryId));
    formData.append("otherCountry", data.otherCountry ?? '');
    formData.append("technologyStack", data.technologyStack);
    formData.append("totalExperience", data.totalExperience.toString());

    if (data.resume) {
      formData.append("resume", data.resume);
    }

    if (data.coverLetter) {
      formData.append("coverLetter", data.coverLetter);
    }
    const result = await dispatch(createApplicant(formData));
    if (createApplicant.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to create applicant" };
}

export const updateApplicantUseCase = async (dispatch: any, data: ApplicantEditFormData) => {
   //Validate Form
    const formResult = applicantEditSchema.safeParse(data);
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const payload : EditApplicantDto = {
        ...data,
        middleName: data.middleName ?? '',
        alternatePhone: data.alternatePhone ?? '',
        identificationId: Number(data.identificationId),
        identificationNumber: data.identificationNumber ?? '',
        addressLine2: data.addressLine2 ?? '',
        otherCity: data.otherCity ?? '',
        otherState: data.otherState ?? '',
        otherCountry: data.otherCountry ?? '',
        totalExperience: Number(data.totalExperience),
    };
    const result = await dispatch(updateApplicant(payload));
    if (updateApplicant.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to update applicant" };
}

export const deleteApplicantUseCase = async (dispatch: any, id: number) => {
    //Dispatch thunk
    const result = await dispatch(deleteApplicant(id));
    if (deleteApplicant.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to delete applicant" };
}