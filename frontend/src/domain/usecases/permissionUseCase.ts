import { fetchPermissions } from "../../application/features/permission/permissionThunk";

export const fetchPermissionsUseCase = async (dispatch: any) => {
    //Dispatch thunk
    const result = await dispatch(fetchPermissions());
    if (fetchPermissions.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch permissions" };
}
