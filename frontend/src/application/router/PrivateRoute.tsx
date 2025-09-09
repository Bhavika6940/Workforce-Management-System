import React, { JSX } from "react";
import { Navigate } from "react-router-dom";
import { useSelector } from "react-redux";
import { ROUTES } from "./routes.ts";


const PrivateRoute = ({ children } : { children: JSX.Element}) => {
    const { accessToken } = useSelector((state: any) => state.auth);

    //If not logged in redirect to login
    if(!accessToken) {
        return <Navigate to={ROUTES.LOGIN} replace />;
    }

    //Otherwise render the page
    return children;
}

export default PrivateRoute;