import React, { useState } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import { Box, Typography, Paper, Alert, Grid } from "@mui/material";
import Button from "../../common/button/Button";
import Input from "../../common/input/Input";
import { useAppSelector } from "../../../../application/store/hook";
import { type ResetPasswordFormData } from "../../../../domain/validations/resetPasswordSchema";
import { useAuthActions } from "../../../../application/hooks/auth";

const ResetPassword = () => {
  const [searchParam] = useSearchParams();
  const { resetUserPasword } = useAuthActions();
  const navigate = useNavigate();
  const tokenFromParam = searchParam.get("token");

  const { loading, success, error, message } = useAppSelector((state) => state.auth);
  const [formData, setFormData] = useState<ResetPasswordFormData>({
    newPassword: "",
    confirmPassword: ""
  });

  const [validationError, setValidationError] = useState<string | null>(null);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleResetPassword = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!tokenFromParam) {
      setValidationError("Invalid reset password link");
      navigate("/login");
    }

    const resetPasswordFormData: ResetPasswordFormData = {
      token: tokenFromParam ?? undefined,
      ...formData
    };

    const result = await resetUserPasword(resetPasswordFormData);

    if (!result.success) {
      setValidationError(result.message!);
    }
    else {
      setValidationError(null);
      navigate("/login");
    }

  }

  return (
    <Box sx={{ minHeight: "100vh", display: "flex", justifyContent: "center", alignItems: "center" }}>
      <Grid container sx={{ marginBottom: "100px" }}>
        <Grid size={{ xs: 12, md: 12 }} sx={{ p: 2, textAlign: "center" }}>
          <Typography variant="h4" gutterBottom>Job Portal</Typography>
        </Grid>
        <Grid size={{ xs: 12, md: 12 }} sx={{ display: "flex", justifyContent: "center" }}>
          <Paper elevation={3} sx={{ p: 4, width: 350, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ textAlign: "center" }}>
              ResetPassword
            </Typography>

            {validationError && !success && <Alert severity="error">{validationError}</Alert>}
            {!validationError && !success && error && <Alert severity="error">{message}</Alert>}
            {success && <Alert severity="success">{message}</Alert>}
            <form onSubmit={handleResetPassword}>
              <Input
                label="New Password"
                type="password"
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
                type="password"
                name="confirmPassword"
                variant="outlined"
                placeholder="Enter your account email address"
                value={formData.confirmPassword}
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
                  label="Save"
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

export default ResetPassword;