import { forgotPasswordSchema, type ForgotPasswordFormData } from "../validations/forgotPasswordSchema";
import { forgotPasswordUser } from "../../application/features/auth/authThunk";
import { store } from "../../application/store/store";

export const forgotPasswordUserUseCase =  async (formData: ForgotPasswordFormData) => {

    //Validate Form
    const result = forgotPasswordSchema.safeParse(formData);
    if (!result.success) {
      return { success: false, error: true, message: result.error?.issues[0]?.message || "Invalid Input" };
    }

    //Disptach Thunk
    const res = await store.dispatch(forgotPasswordUser(formData));
    if(res.meta.requestStatus === "fulfilled") 
    {
      return {success: true }
    } 
    else {
      return { success: false, error: true, message: res.payload as string || "Invalid Input"}
    }
}