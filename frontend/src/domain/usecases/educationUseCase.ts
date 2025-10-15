import { fetchByApplicantId, fetchEducation, createEducation, deleteEducation, updateEducation } from "../../application/features/education/educationThunk";
import { educationAddSchema, type EducationAddFormData } from "../../domain/validations/educationSchema";
import type { CreateEducationDto, EditEducationDto } from "../dto/education.dto";

export const fetchByApplicantIdUseCase = async (dispatch: any, id: string) => {
    //Dispatch thunk
    const result = await dispatch(fetchByApplicantId(id));
    if (fetchByApplicantId.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fecth education by id" };
}

export const fetchEducationUseCase = async (dispatch: any, id: string) => {
    //Dispatch thunk
    const result = await dispatch(fetchEducation(id));
    if (fetchEducation.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fecth education by id" };
}

export const createEducationUseCase  = async (dispatch: any, data: EducationAddFormData) => {
   //Validate Form
    const formResult = educationAddSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
      const payload : CreateEducationDto = {
       ...data, 
        percentage: Number(data.percentage),
        cgpa: Number(data.cgpa),
        grade: data.grade ?? '',
        startDate: data.startDate?.toISOString(),
        endDate: data.endDate?.toISOString()  
      }
    const result = await dispatch(createEducation(payload));
    if (createEducation.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to create education" };
}

export const updateEducationUseCase = async (dispatch: any, data: any) => {
    //Validate Form
    // const formResult = educationEditSchema.safeParse(data)
    // if(!formResult.success) {
    //   return { 
    //     success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    // }

    //Dispatch thunk
    const payload : EditEducationDto = {
      ...data,
      percentage: Number(data.percentage),
      cgpa: Number(data.cgpa),
      grade: data.grade ?? '',
      startDate: data.startDate.toISOString(),
      endDate: data.endDate.toISOString(),
    }
    
    const result = await dispatch(updateEducation(payload));
    if (updateEducation.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to update education" };
}

export const deleteEducationUseCase = async (dispatch: any, id: number) => {
    //Dispatch thunk
    const result = await dispatch(deleteEducation(id));
    if (deleteEducation.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to delete education" };
}