import { resetPasswordSchema, type ResetPasswordFormData } from "../validations/resetPasswordSchema";
import { resetPasswordUser } from "../../application/features/auth/authThunk";

export const resetPasswordUserUseCase =  async (dispatch: any, formData: ResetPasswordFormData) => {

    //Validate Form
    const formResult = resetPasswordSchema.safeParse(formData);
    if (!formResult.success) {
      return { success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch Thunk
    const result = await dispatch(resetPasswordUser(formData));
    if(resetPasswordUser.fulfilled.match(result)) 
    {
      return { success: true, data: result.payload.data, message: result.payload.message };
    } 
    else {
    return { success: false, error: true, message: result.payload as string || "Invalid Input"}
    }
}