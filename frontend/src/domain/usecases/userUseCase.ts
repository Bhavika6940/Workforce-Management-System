import { fetchAllFilterUsers, fetchUsersByRoles, fetchUser, createUser, deleteUser, updateUser } from "../../application/features/user/userThunk";
import { userAddSchema, userEditSchema, type UserAddFormData, type UserEditFormData } from "../../domain/validations/userSchema";
import type { PaginatedApiParams } from "../shared/apiResponse";

export const fetchAllFilterUserUseCase = async (dispatch: any,
      params: PaginatedApiParams
  ) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllFilterUsers(params));
    if (fetchUser.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch user by id" };
}

export const fetchUsersByRolesUseCase = async (dispatch: any, roleNames: string[]) => {
    //Dispatch thunk
    const result = await dispatch(fetchUsersByRoles(roleNames));
    if (fetchUser.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch user by id" };
}

export const fetchUserUseCase = async (dispatch: any, id: string) => {
    //Dispatch thunk
    const result = await dispatch(fetchUser(id));
    if (fetchUser.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch user by id" };
}

export const createUserUseCase  = async (dispatch: any, data: UserAddFormData) => {
   //Validate Form
    const formResult = userAddSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const result = await dispatch(createUser(data));
    if (createUser.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to create user" };
}

export const updateUserUseCase = async (dispatch: any, data: UserEditFormData) => {
   //Validate Form
    const formResult = userEditSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const result = await dispatch(updateUser(data));
    if (updateUser.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to update user" };
}

export const deleteUserUseCase = async (dispatch: any, id: number) => {
    //Dispatch thunk
    const result = await dispatch(deleteUser(id));
    if (deleteUser.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to delete user" };
}