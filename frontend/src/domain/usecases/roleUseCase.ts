import { fetchAllRoles, fetchRole, createRole, deleteRole, updateRole } from "../../application/features/role/roleThunk";
import { roleAddSchema, roleEditSchema, type RoleAddFormData, type RoleEditFormData } from "../../domain/validations/roleSchema";
import type { EditRoleDto } from "../dto/role.dto";

export const fetchAllRoleUseCase = async (dispatch: any) => {
    //Dispatch thunk
    const result = await dispatch(fetchAllRoles());
    if (fetchRole.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch role by id" };
}

export const fetchRoleUseCase = async (dispatch: any, id: string) => {
    //Dispatch thunk
    const result = await dispatch(fetchRole(id));
    if (fetchRole.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch role by id" };
}

export const createRoleUseCase  = async (dispatch: any, data: RoleAddFormData) => {
   //Validate Form
    const formResult = roleAddSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const result = await dispatch(createRole(data));
    if (createRole.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to create role" };
}

export const updateRoleUseCase = async (dispatch: any, data: RoleEditFormData) => {
   //Validate Form
    const formResult = roleEditSchema.safeParse(data)
    if(!formResult.success) {
      return { 
        success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch thunk
    const payload : EditRoleDto = {
        id: data.id,
        displayName: data.displayName,
        isActive: data.isActive,
        permissions: data.permissions?.map((p) => ({
                    permissionId: p.permissionId,
                    isActive: p.isActive
        })) ?? [],
    };

    const result = await dispatch(updateRole(payload));
    if (updateRole.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to update role" };
}

export const deleteRoleUseCase = async (dispatch: any, id: number) => {
    //Dispatch thunk
    const result = await dispatch(deleteRole(id));
    if (deleteRole.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to delete role" };
}