import { loginSchema, type LoginFormData } from "../../validations/loginSchems";
import { loginUser } from "../../../application/features/auth/authThunk";
import { store } from "../../../application/store/store";

export const loginUserUseCase =  async (formData: LoginFormData) => {

    //Validation using zod
    const result = loginSchema.safeParse(formData);
    if (!result.success) {
      return { success: false, error: result.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch login thunk
    const res = await store.dispatch(loginUser(formData));
    if(res.meta.requestStatus === "fulfilled") 
    {
      return {success: true }
    } 
    else {
      return { success: false, error: res.payload as string}
    }
}