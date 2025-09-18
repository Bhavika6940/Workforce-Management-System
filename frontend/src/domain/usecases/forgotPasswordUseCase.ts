import { forgotPasswordSchema, type ForgotPasswordFormData } from "../validations/forgotPasswordSchema";
import { forgotPasswordUser } from "../../application/features/auth/authThunk";
import { store } from "../../application/store/store";

export const forgotPasswordUserUseCase =  async (formData: ForgotPasswordFormData) => {

    //Validation using zod
    const result = forgotPasswordSchema.safeParse(formData);
    if (!result.success) {
      return { success: false, error: true, message: result.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch forgotPassword thunk
    const res = await store.dispatch(forgotPasswordUser(formData));
    if(res.meta.requestStatus === "fulfilled") 
    {
      return {success: true }
    } 
    else {
      return { success: false, error: true, message: (res.payload as any).message || "Invalid Input"}
    }
}