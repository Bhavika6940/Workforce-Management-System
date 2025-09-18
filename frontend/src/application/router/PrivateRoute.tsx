import React from "react";
import { Navigate, Outlet } from "react-router-dom";
import { ROUTES } from "./routes";
import { useAppSelector } from "../store/hook";

const PrivateRoute = () => {
  const { accessToken } = useAppSelector((state: any) => state.auth);

  // If not logged in, redirect to login
  if (!accessToken) {
    return <Navigate to={ROUTES.LOGIN} replace />;
  }

  return <Outlet />;
};

export default PrivateRoute;
