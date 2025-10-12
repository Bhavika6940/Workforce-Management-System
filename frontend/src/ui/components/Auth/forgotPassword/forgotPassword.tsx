import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { Box, Typography, Paper, Alert, Grid } from "@mui/material";
import Button from "../../common/button/Button";
import Input from "../../common/input/Input";
import { useAppSelector } from "../../../../application/store/hook";
import { type ForgotPasswordFormData } from "../../../../domain/validations/forgotPasswordSchema";
import { useDispatch } from "react-redux";
import { clearAuth } from "../../../../application/features/auth/authSlice";
import { useAuthActions } from "../../../../application/hooks/auth";

const ForgotPassword = () => {
  const navigate = useNavigate();
  const dispatch = useDispatch();
  const { forgotPasword } = useAuthActions();

  const { loading, success, error, message } = useAppSelector((state) => state.auth);
  const [formData, setFormData] = useState<ForgotPasswordFormData>({
    username: "",
    email: ""
  });

  const [validationError, setValidationError] = useState<string | null>(null);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleForgotPassword = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    const result = await forgotPasword(formData);
    if (!result.success) {
      setValidationError(result.message!);
    }
    else {
      setValidationError(null);
      navigate("/login");
    }
  }

  useEffect(() => {
    dispatch(clearAuth());
  }, [dispatch]);

  return (
    <Box sx={{ minHeight: "100vh", display: "flex", justifyContent: "center", alignItems: "center" }}>
      <Grid container sx={{ marginBottom: "100px" }}>
        <Grid size={{ xs: 12, md: 12 }} sx={{ p: 2, textAlign: "center" }}>
          <Typography variant="h4" gutterBottom>Job Portal</Typography>
        </Grid>
        <Grid size={{ xs: 12, md: 12 }} sx={{ display: "flex", justifyContent: "center" }}>
          <Paper elevation={3} sx={{ p: 4, width: 350, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ textAlign: "center" }}>
              ForgotPassword
            </Typography>

            {validationError && <Alert severity="error">{validationError}</Alert>}
            {!validationError && error && <Alert severity="error">{message}</Alert>}
            {success && <Alert severity="success">{message}</Alert>}

            <form onSubmit={handleForgotPassword}>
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
                label="Email"
                type="text"
                name="email"
                variant="outlined"
                placeholder="Enter your account email address"
                value={formData.email}
                onChange={handleChange}
                required
                fullWidth
              />

              <Box gap={1} sx={{ mt: 2, display: "flex", justifyContent: "center" }}>
                <Button
                  label="Back to Login"
                  variant="primary"
                  styleType="outlined"
                  disabled={loading}
                  type="button"
                  onClick={() => navigate('/login')}
                />
                <Button
                  label="Send Email"
                  variant="primary"
                  styleType="contained"
                  disabled={loading}
                  type="submit"
                />
              </Box>
            </form>
          </Paper>
        </Grid>
      </Grid>
    </Box>
  );
};

export default ForgotPassword;