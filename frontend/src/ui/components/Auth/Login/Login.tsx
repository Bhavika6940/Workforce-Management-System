import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Box, Typography, Paper, Alert, Grid } from "@mui/material";
import Button from "../../common/button/Button";
import Input from "../../common/input/Input";
import { useAppSelector } from "../../../../application/store/hook";
import { type LoginFormData } from "../../../../domain/validations/loginSchema";
import { useAuthActions } from "../../../../application/hooks/auth";

const Login = () => {
  const navigate = useNavigate();

  const { loading, success, error, message } = useAppSelector((state) => state.auth);
  const [formData, setFormData] = useState<LoginFormData>({
    username: "",
    password: ""
  });

  const [validationError, setValidationError] = useState<string | null>(null);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const { loginUser } = useAuthActions();

  const handleLogin = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    const result = await loginUser(formData);
    if (!result.success) {
      setValidationError(result.message!);
    }
    else {
      setValidationError(null);
      navigate("/dashboard");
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
              Login
            </Typography>
            {validationError && !success && <Alert severity="error">{validationError}</Alert>}
            {!validationError && !success && error && <Alert severity="error">{message}</Alert>}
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
                label="Password"
                type="password"
                name="password"
                variant="outlined"
                placeholder="Enter your password"
                value={formData.password}
                onChange={handleChange}
                required
                fullWidth
              />

              <Box gap={1} sx={{ mt: 2, display: "flex", justifyContent: "center" }}>
                <Button label="Login" variant="primary" styleType="contained" disabled={loading} type="submit" fullWidth />
              </Box>
            </form>

            <Typography
              variant="body2"
              sx={{ mt: 2, cursor: "pointer", color: "primary.main" }}
              onClick={() => navigate("/forgot-password")}
            >
              Forgot Password?
            </Typography>
          </Paper>
        </Grid>
      </Grid>
    </Box>
  );
};

export default Login;