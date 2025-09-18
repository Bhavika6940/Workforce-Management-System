import { resetPasswordSchema, type ResetPasswordFormData } from "../validations/resetPasswordSchema";
import { resetPasswordUser } from "../../application/features/auth/authThunk";
import { store } from "../../application/store/store";

export const resetPasswordUserUseCase =  async (formData: ResetPasswordFormData) => {

    //Validation using zod
    const result = resetPasswordSchema.safeParse(formData);
    if (!result.success) {
      return { success: false, error: result.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch resetPassword thunk
    const res = await store.dispatch(resetPasswordUser(formData));
    if(res.meta.requestStatus === "fulfilled") 
    {
      return {success: true }
    } 
    else {
      return { success: false, error: res.payload as string}
    }
}