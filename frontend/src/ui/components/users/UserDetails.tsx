import react, { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { fetchUser } from "../../../application/features/user/userThunk";
import { clearSelectedUser } from "../../../application/features/user/userSlice";
import { Box, Typography, Paper, CircularProgress, Alert } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";

const UserDetails = () => {
    const { id } = useParams<{ id: string}>();
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { selectedUser, loading, success, error, message } = useAppSelector((state) => state.user);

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

    return (
    <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, width: 550, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ textAlign: "center"}}>
                User Details
            </Typography>
            <Typography>ID: <strong>{selectedUser.id}</strong></Typography>
            <Typography>Username: <strong>{selectedUser.username}</strong></Typography>
            <Typography>First name: <strong>{selectedUser.firstName}</strong></Typography>
            <Typography>Middle name: <strong>{selectedUser.lastName}</strong></Typography>
            <Typography>Email: <strong>{selectedUser.email}</strong></Typography>
            <Typography>Roles: <strong>{selectedUser.roles.map(r => r.displayName).join(",")}</strong></Typography>

            <Box gap={1} sx={{ display: "flex", justifyContent: "center", alignItems:"center"}}>
                <Button 
                    label="Edit" 
                    styleType="contained" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/user/update/${selectedUser.id}`)}
                />
                <Button 
                    label="Back to List" 
                    styleType="outlined" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/users`)}    
                />
            </Box>
        </Paper>
        </Box>
    );
};

export default UserDetails;