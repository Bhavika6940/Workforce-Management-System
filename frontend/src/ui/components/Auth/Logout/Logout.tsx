import React from "react";
import { clearAuth } from "../../../../application/features/auth/authSlice";
import { useNavigate } from "react-router-dom";
import Button from "../../Button/Button";
import { useAppDispatch } from "../../../../application/store/hook";

const Logout = () => {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    
    const handleLogout = () => {
        dispatch(clearAuth());
        navigate("/login");
    }

    return <Button label="Logout" onClick={handleLogout} />
}

export default Logout;