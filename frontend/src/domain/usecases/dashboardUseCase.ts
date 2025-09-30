import { fetchDashboard } from "../../application/features/dashboard/dashboardThunk";

export const fetchDashboardUseCase = async (dispatch: any) => {
    //Dispatch thunk
    const result = await dispatch(fetchDashboard());
    if (fetchDashboard.fulfilled.match(result)) {
      return { success: true, data: result.payload.data, message: result.payload.message };   
    }

    return {success: false, error: true, message: result.payload as string || "Failed to fecth Dashboard" };
}