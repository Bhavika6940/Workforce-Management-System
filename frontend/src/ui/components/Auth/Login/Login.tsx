import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Box, Typography, Paper, Alert } from "@mui/material";
import Button from "../../common/button/Button";
import Input from "../../common/input/Input";
import { useAppSelector } from "../../../../application/store/hook";
import { type LoginFormData } from "../../../../domain/validations/loginSchema";
import { loginUserUseCase } from "../../../../domain/usecases/loginUserUserCase";

const Login = () => {
  const navigate = useNavigate();

  const {loading, success, error, message} = useAppSelector((state) => state.auth);
  const [formData, setFormData] = useState<LoginFormData>({
    username: "",
    password: ""
  });

  const [validationError, setValidationError] = useState<string | null>(null);

  const handleChange = (e : React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleLogin = async (e : React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    const result = await loginUserUseCase(formData);
    if(!result.success) 
    {
      setValidationError(result.error!);
    }
    else 
    {
      setValidationError(null);
      navigate("/dashboard");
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
                Login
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

                <Box sx={{ mt: 2, display: "flex", justifyContent: "center"}}>
                    <Button label="Login" variant="primary" styleType="contained" disabled={loading}  type="submit" fullWidth/>
                </Box>
            </form>

            <Typography 
                variant="body2" 
                sx={{ mt:2, cursor: "pointer", color:"primary.main" }}
                onClick={() => navigate("/reset-password")} 
            >
                Forgot Password?
            </Typography>
        </Paper>
    </Box>
  );
};

export default Login;