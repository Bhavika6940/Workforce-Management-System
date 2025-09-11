import React, { type JSX } from "react";
import { Navigate } from "react-router-dom";
import { ROUTES } from "./routes";
import { useAppSelector } from "../store/hook";


const PrivateRoute = ({ children } : { children: JSX.Element}) => {
    const { accessToken } = useAppSelector((state: any) => state.auth);

    //If not logged in redirect to login
    if(!accessToken) {
        return <Navigate to={ROUTES.LOGIN} replace />;
    }

    //Otherwise render the page
    return children;
}

export default PrivateRoute;