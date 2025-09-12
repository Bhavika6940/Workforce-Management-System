import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import { resetPasswordUser } from "../../../../application/features/auth/authThunk";
import { Box, Typography, Paper, Alert } from "@mui/material";
import Button from "../../Button/Button";
import Input from "../../Input/Input";
import ResetPasswordDto from "../../../../domain/models/Auth/ResetPasswordDto";
import { useAppDispatch, useAppSelector } from "../../../../application/store/hook";

const ResetPassword = () => {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const [formData, setFormData] = useState(new ResetPasswordDto());
    const { loading, success, error, message } = useAppSelector((state) => state.auth);

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => setFormData({ ...formData, [e.target.name] : e.target.value });

    const handleLogin = (e :React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        if(!formData.username || !formData.newPassword) return;
        dispatch(resetPasswordUser(formData)).then((res) => {
            if(res.meta.requestStatus === "fulfilled") 
            {
                navigate("/login");
            }
        });
    };

    return (
        <Box sx={{
            minHeight: "100vh",
            display: "flex",
            justifyContent: "center",
            alignItems: "center",
            //background: "linear-gradient(135deg, #667eea, #764ba2)"
        }}>
            <Paper elevation={3} sx={{ p: 4, width: 350, borderRadius: 2, textAlign: "left" }}>
                <Typography variant="h5" gutterBottom sx={{ textAlign: "center" }}>
                    Reset Password
                </Typography>

                {error && <Alert severity="error">{message}</Alert>}
                {success && <Alert severity="success">{message}</Alert>}

                <form onSubmit={handleLogin}>
                     <Input
                        label="Username"
                        type="text"
                        name="username"
                        variant="outlined"
                        placeholder="Enter your username"
                        value={formData.username}
                        onChange={handleChange}
                        required
                    />
                    <Input
                        label="New Password"
                        type="password"
                        name="newPassword"
                        variant="outlined"
                        placeholder="Enter your new password"
                        value={formData.newPassword}
                        onChange={handleChange}
                        required
                    />
                </form>
                <Box sx={{ mt: 2, display: "flex", justifyContent: "center"}}>
                    <Button label="Reset Password" variant="primary" styleType="contained" disabled={loading} type="submit"/>
                </Box>
                       
            </Paper>
        </Box>
    );
};

export default ResetPassword;