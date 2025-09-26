import { loginSchema, type LoginFormData } from "../validations/loginSchema";
import { loginUser } from "../../application/features/auth/authThunk";

export const loginUserUseCase =  async (dispatch: any, formData: LoginFormData) => {

    //Validate
    const formResult = loginSchema.safeParse(formData);
    if (!formResult.success) {
      return { success: false, error: true, message: formResult.error?.issues[0]?.message || "Invalid Input" };
    }

    //Dispatch Thunk
    const result = await dispatch(loginUser(formData));
    if(loginUser.fulfilled.match(result)) 
    {
      return { success: true, data: result.payload.data, message: result.payload.message };
    } 

    return { success: false, error: true, message: result.payload as string || "Invalid Input"}
}