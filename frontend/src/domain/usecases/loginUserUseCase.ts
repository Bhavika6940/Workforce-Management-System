import { loginSchema, type LoginFormData } from "../validations/loginSchema";
import { loginUser } from "../../application/features/auth/authThunk";
import { store } from "../../application/store/store";

export const loginUserUseCase =  async (formData: LoginFormData) => {

    //Validation using zod
    const result = loginSchema.safeParse(formData);
    if (!result.success) {
      return { success: false, error: true, message: result.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch login thunk
    const res = await store.dispatch(loginUser(formData));
    if(res.meta.requestStatus === "fulfilled") 
    {
      return {success: true }
    } 
    else {
      return { success: false, error: true, message: (res.payload as any).message || "Invalid Input"}
    }
}