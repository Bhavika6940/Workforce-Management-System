import { forgotPasswordSchema, type ForgotPasswordFormData } from "../validations/forgotPasswordSchema";
import { forgotPasswordUser } from "../../application/features/auth/authThunk";

export const forgotPasswordUseCase =  async (dispatch: any, formData: ForgotPasswordFormData) => {

    //Validate Form
    const formResult = forgotPasswordSchema.safeParse(formData);
    if (!formResult.success) {
      return { success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Disptach Thunk
    const result = await dispatch(forgotPasswordUser(formData));
    if(forgotPasswordUser.fulfilled.match(result)) 
    {
      return { success: true, data: result.payload.data, message: result.payload.message };
    } 
    else {
      return { success: false, error: true, message: result.payload as string || "Invalid Input"}
    }
}