import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Box, Typography, Paper, Alert } from "@mui/material";
import Button from "../../common/button/Button";
import Input from "../../common/input/Input";
import { useAppSelector } from "../../../../application/store/hook";
import { type ResetPasswordFormData } from "../../../../domain/validations/resetPasswordSchema";
import { resetPasswordUserUseCase } from "../../../../domain/usecases/resetPasswordUseCase";

const ResetPassword = () => {
  const navigate = useNavigate();

  const {loading, success, error, message} = useAppSelector((state) => state.auth);
  const [formData, setFormData] = useState<ResetPasswordFormData>({
    newPassword: "",
    confirmPassword: ""
  });

  const [validationError, setValidationError] = useState<string | null>(null);

  const handleChange = (e : React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleResetPassword = async (e : React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    const result = await resetPasswordUserUseCase(formData);
    if(!result.success) 
    {
      setValidationError(result.error!);
    }
    else 
    {
      setValidationError(null);
      navigate("/login");
    }
    
  }

  return (
    <Box sx={{
        minHeight: "100vh",
        display: "flex",
        justifyContent: "center",
        alignItems: "center",
    }}>
      <Paper elevation={3} sx={{ p: 4, width: 350, borderRadius: 2, textAlign: "left" }}>
        <Typography variant="h5" gutterBottom sx={{  textAlign: "center" }}>
            ResetPassword
        </Typography>

        {validationError && <Alert severity="error">{validationError}</Alert>}
        {!validationError && error && <Alert severity="error">{message}</Alert>}
        {success && <Alert severity="success">{message}</Alert>}
        <form onSubmit={handleResetPassword}>
              <Input
              label="New Password"
              type="text"
              name="newPassword"
              variant="outlined"
              placeholder="Enter your username"
              value={formData.newPassword}
              onChange={handleChange}
              required
              fullWidth
            />

            <Input
              label="Confirm Password"
              type="text"
              name="confirmPassword"
              variant="outlined"
              placeholder="Enter your account email address"
              value={formData.confirmPassword}
              onChange={handleChange}
              required
              fullWidth
            />

           <Box gap={1} sx={{ mt: 2, display: "flex", justifyContent: "center"}}>
                <Button 
                    label="Save" 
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
        </form>
      </Paper>
    </Box>
  );
};

export default ResetPassword;