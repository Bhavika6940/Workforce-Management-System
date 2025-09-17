import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import { resetPasswordUser } from "../../../../application/features/auth/authThunk";
import { Box, Typography, Paper, Alert } from "@mui/material";
import Button from "../../common/button/Button";
import Input from "../../common/input/Input";
import { useAppDispatch, useAppSelector } from "../../../../application/store/hook";
import type { ResetPasswordFormData } from "../../../../domain/validations/resetPasswordSchema";

const ResetPassword = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const [formData, setFormData] = useState<ResetPasswordFormData>({
    username: "",
    newPassword: ""
  });

  const [validationError, setValidationError] = useState<string | null>(null);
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
        setValidationError('');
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

            {validationError && <Alert severity="error">{validationError}</Alert>}
            {!validationError && error && <Alert severity="error">{message}</Alert>}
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
                    fullWidth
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
                    fullWidth
                />
            </form>
            <Box gap={1} sx={{ mt: 2, display: "flex", justifyContent: "center"}}>
                <Button 
                    label="Reset Password" 
                    variant="primary" 
                    styleType="contained" 
                    disabled={loading} 
                    type="submit"/>
                <Button 
                    label="Back to Login" 
                    variant="primary" 
                    styleType="outlined" 
                    disabled={loading} 
                    type="button" 
                    onClick={() => navigate('/login')} />
            </Box>
        </Paper>
    </Box>
  );
};

export default ResetPassword;