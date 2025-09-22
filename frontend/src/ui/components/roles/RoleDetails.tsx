import { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { fetchRole } from "../../../application/features/role/roleThunk";
import { clearSelectedRole } from "../../../application/features/role/roleSlice";
import { Box, Paper, CircularProgress, Alert, Typography, Grid } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";

const RoleDetails = () => {
    const { id } = useParams<{ id: string}>();
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { selectedRole, loading, error, message } = useAppSelector((state) => state.role);

    useEffect(() => {
        if(id) {
            dispatch(fetchRole(id));
        }
        return () => {
            dispatch(clearSelectedRole());
        };
    }, [id, dispatch]);

    if(loading) {
        return (
            <Box textAlign="center" mt={4}>
                <CircularProgress />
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
    <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, width: 550, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                Role Details
            </Typography>
            
            {roleDetails.map((item) => (
                <Grid container spacing={2} columns={12}>
                    <Grid size={4}>
                        <Typography>{item.label}:</Typography>
                    </Grid>
                    <Grid size={8}>
                        <Typography sx={{ fontWeight:"bold" }}>{item.value}</Typography>
                    </Grid>
                </Grid>
            ))}

            <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                <Button 
                    label="Back to List" 
                    styleType="outlined" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/roles`)}    
                />
                <Button 
                    label="Edit" 
                    styleType="contained" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/roles/edit/${selectedRole.id}`)}
                />
            </Box>
        </Paper>
    </Box>
    );
};

export default RoleDetails;