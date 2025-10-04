import { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { clearSelectedUser } from "../../../application/features/user/userSlice";
import { Box, Paper, Alert, Typography, Grid } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";
import { useUserActions } from "../../../application/hooks/user";
import CircularLoader from "../common/circularLoader/CircularLoader";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";

const UserDetails = () => {
    const { id } = useParams<{ id: string}>();
    const { fetchUser }  = useUserActions();
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { hasPermissions } = useAuthorization();
    const { selectedUser, loading, error, message } = useAppSelector((state) => state.user);

    useEffect(() => {
        if(id) {
            fetchUser(id);
        }
        return () => {
            dispatch(clearSelectedUser());
        };
    }, [id, dispatch, fetchUser]);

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

    if(!selectedUser) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">No user details available</Alert>
            </Box>
        )
    }

    const userDetails = [
        {label: "ID", value: selectedUser.id},
        {label: "Username", value: selectedUser.username},
        {label: "First Name", value: selectedUser.firstName},
        {label: "Last Name" , value: selectedUser.lastName},
        {label: "Email", value: selectedUser.email},
        {label: "Roles", value: selectedUser.roles.map(r => r.displayName).join(",") },
        {label: "Is Active", value: !!selectedUser.isActive ? "Yes" : "No"}
    ];

    return (
        <Box  sx={{ p: 4 }}>
            <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }}>
                <Grid size={{ xs: 12, md: 6 }}>
                    <Grid>
                        <Typography variant="subtitle1" color="text.primary" sx={{ pb: 3 }}>User Details</Typography>
                    </Grid>
                    <Grid container spacing={2}>
                        {userDetails.map((item) => (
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
                            onClick={() => navigate(`/users`)}    
                        />
                        {hasPermissions(PERMISSIONSCONSTANT.USER.EDIT) &&
                            <Button 
                                label="Edit" 
                                styleType="contained" 
                                variant="primary" 
                                type="button" 
                                onClick={() => navigate(`/users/edit/${selectedUser.id}`)}
                            />
                        }
                    </Box>
                </Grid>
            </Paper>
        </Box>
    );
};

export default UserDetails;