import { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { clearSelectedRole } from "../../../application/features/role/roleSlice";
import { Box, Paper, Alert, Typography, Grid } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";
import CircularLoader from "../common/circularLoader/CircularLoader";
import { useRoleActions } from "../../../application/hooks/role";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";

const RoleDetails = () => {
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    
    const { id } = useParams<{ id: string}>();
    const { fetchRole } = useRoleActions();
    const { hasPermissions } = useAuthorization();
    const { selectedRole, loading, error, message } = useAppSelector((state) => state.role);

    useEffect(() => {
        if(id) {
            fetchRole(id);
        }
        return () => {
            dispatch(clearSelectedRole());
        };
    }, [dispatch, fetchRole, id]);

    if(loading) {
        return (
            <Box textAlign="center" mt={4}>
                <CircularLoader />
            </Box>
        );
    }

    if(error) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">{message}</Alert>
            </Box>
        );
    }

    if(!selectedRole) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">No role details available</Alert>
            </Box>
        )
    }

    const roleDetails = [
        {label: "ID", value: selectedRole.id},
        {label: "Role name", value: selectedRole.name},
        {label: "Role display name", value: selectedRole.displayName},
        {label: "Is Active", value: !!selectedRole.isActive ? "Yes" : "No"}
    ];

    return (
        <Box sx={{ p: 4 }}>
            <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }}>
                <Grid size={{ xs: 12, md: 6}}>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <Typography variant="subtitle1" color="text.primary" sx={{ pb: 3 }}>Role Details</Typography>
                    </Grid>
                    <Grid container spacing={2}>
                        {roleDetails.map((item) => (
                            <Grid size={{ xs: 12, md: 4}}>
                                <Box>
                                    <Typography variant="subtitle2" color="text.secondary">
                                        {item.label}
                                    </Typography>
                                    <Typography variant="body1">
                                        {item.value}
                                    </Typography>
                                </Box>
                         </Grid>
                        ))}
                    </Grid>
                    <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                        <Button 
                            label="Back to List" 
                            styleType="outlined" 
                            variant="primary" 
                            type="button" 
                            onClick={() => navigate(`/roles`)}    
                        />
                        {hasPermissions(PERMISSIONSCONSTANT.ROLE.UPDATE) &&
                            <Button
                                label="Edit"
                                styleType="contained"
                                variant="primary"
                                type="button"
                                onClick={() => navigate(`/roles/edit/${selectedRole.id}`)}
                            />
                        }
                    </Box>
                </Grid>
           </Paper>
        </Box>
    );
};

export default RoleDetails;