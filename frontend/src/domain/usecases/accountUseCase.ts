import { fetchUserProfile } from "../../application/features/acccount/accountThunk";

export const fetchUserProfileByIdUseCase = async (dispatch: any, id: string) => {
    //Dispatch thunk
    const result = await dispatch(fetchUserProfile(id));
    if (fetchUserProfile.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fetch user by id" };
};