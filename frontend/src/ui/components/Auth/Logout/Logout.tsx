import React from "react";
import { useDispatch } from "react-redux";
import { clearAuth } from "../../../../application/features/auth/authSlice";
import { useNavigate } from "react-router-dom";
import Button from "../../Button/Button";

const Logout = () => {
    const dispatch = useDispatch();
    const navigate = useNavigate();
    
    const handleLogout = () => {
        dispatch(clearAuth());
        navigate("/login");
    }

    return <Button label="Logout" onClick={handleLogout} />
}

export default Logout;