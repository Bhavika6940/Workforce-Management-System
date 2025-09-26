import { loginUserUseCase } from "../../domain/usecases/loginUserUseCase";
import { resetPasswordUserUseCase } from "../../domain/usecases/resetPasswordUseCase";
import { useAppDispatch } from "../store/hook";

export const useAuthActions = () => {
    const dispatch = useAppDispatch();

    const loginUser = async(formData: any) => {
        return await loginUserUseCase(dispatch, formData);
    }
    
    const resetUserPasword = async(formData: any) => {
        return await resetPasswordUserUseCase(dispatch, formData);
    }
    
    return { loginUser, resetUserPasword };
}
