import React, { useState } from "react";
import { loginUser } from "../../../../application/features/auth/authThunk";
import { useNavigate } from "react-router-dom";
import { Box, Typography, Paper, Alert } from "@mui/material";
import Button from "../../Button/Button";
import Input from "../../Input/Input";
import LoginDto from "../../../../domain/models/Auth/LoginDto";
import { useAppDispatch, useAppSelector } from "../../../../application/store/hook";

const Login = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const { loading, error, success, message } = useAppSelector((state) => state.auth);
  const [formData, setFormData] = useState(new LoginDto());

  const handleChange = (e : React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleLogin = (e : React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if(!formData.username || !formData.password) return;
    
    dispatch(loginUser(formData)).then((res) => {
      if(res.meta.requestStatus === "fulfilled") 
      {
          navigate("/dashboard");
      }
    });
  }

  return (
    <Box sx={{
        minHeight: "100vh",
        display: "flex",
        justifyContent: "center",
        alignItems: "center",
        //background: "linear-gradient(135deg, #667eea, #764ba2)" 
    }}>
        <Paper elevation={3} sx={{ p:4, width: 350, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{  textAlign: "center" }}>
                Login
            </Typography>

            {error && <Alert severity="error">{error}</Alert>}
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
                      label="Password"
                      type="password"
                      name="password"
                      variant="outlined"
                      placeholder="Enter your password"
                      value={formData.password}
                      onChange={handleChange}
                      required
                    />

                <Box sx={{ mt: 2, display: "flex", justifyContent: "center"}}>
                    <Button label="login" variant="primary" styleType="contained" disabled={loading}  type="submit" fullWidth/>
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