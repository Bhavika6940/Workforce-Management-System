import { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { fetchUser } from "../../../application/features/user/userThunk";
import { clearSelectedUser } from "../../../application/features/user/userSlice";
import { Box, Paper, CircularProgress, Alert, Typography, Grid } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";

const UserDetails = () => {
    const { id } = useParams<{ id: string}>();
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { selectedUser, loading, error, message } = useAppSelector((state) => state.user);

    useEffect(() => {
        if(id) {
            dispatch(fetchUser(id));
        }
        return () => {
            dispatch(clearSelectedUser());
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
    <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, width: 550, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                User Details
            </Typography>
            
            {userDetails.map((item) => (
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
                    onClick={() => navigate(`/users`)}    
                />
                <Button 
                    label="Edit" 
                    styleType="contained" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/users/edit/${selectedUser.id}`)}
                />
            </Box>
        </Paper>
    </Box>
    );
};

export default UserDetails;