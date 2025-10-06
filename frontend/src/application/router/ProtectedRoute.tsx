import { useAuthorization } from "../hooks/useAuthorization";
import { Box } from "@mui/material";
import CircularLoader from "../../ui/components/common/circularLoader/CircularLoader";
import { Navigate } from "react-router-dom";

interface ProtectedRouteProps {
  permission: string;
  children: React.ReactNode;
}

export function ProtectedRoute({ permission, children }: ProtectedRouteProps) {
  const { hasPermissions, permissions } = useAuthorization();

  if (permissions.length === 0) {
    return (
      <Box textAlign="center" mt={4}>
          <CircularLoader />
      </Box>
    );
  }

  //Permission Check
  if (!hasPermissions(permission)) {
    return <Navigate to="/unauthorized" replace />;
  }

  return <>{children}</>;
}