import { useEffect } from "react";
import { clearAuth } from "../../../../application/features/auth/authSlice";
import { useNavigate } from "react-router-dom";
import { useAppDispatch } from "../../../../application/store/hook";

const Logout = () => {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    
    useEffect(() => {
        dispatch(clearAuth());
        navigate("/login");
    }, [dispatch, navigate]);

    return null;
}

export default Logout;