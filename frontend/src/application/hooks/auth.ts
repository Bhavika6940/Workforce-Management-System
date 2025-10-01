import { forgotPasswordUseCase } from "../../domain/usecases/forgotPasswordUseCase";
import { loginUserUseCase } from "../../domain/usecases/loginUserUseCase";
import { resetPasswordUseCase } from "../../domain/usecases/resetPasswordUseCase";
import { useAppDispatch } from "../store/hook";

export const useAuthActions = () => {
    const dispatch = useAppDispatch();

    const loginUser = async(formData: any) => {
        return await loginUserUseCase(dispatch, formData);
    }
    
    const resetUserPasword = async(formData: any) => {
        return await resetPasswordUseCase(dispatch, formData);
    }
    
    const forgotPasword = async(formData: any) => {
        return await forgotPasswordUseCase(dispatch, formData);
    }
    
    return { loginUser, resetUserPasword, forgotPasword };
}
