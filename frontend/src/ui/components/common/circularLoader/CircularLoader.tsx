import React from "react";
import { CircularProgress, Box } from "@mui/material";

interface CircularLoaderProps {
  size?: number;
  thickness?: number;
  color?: "primary" | "secondary" | "inherit";
  centered?: boolean;
}

const CircularLoader: React.FC<CircularLoaderProps> = ({
  size = 60,
  thickness = 4,
  color = "primary",
}) => {
  return (
    <Box 
      sx={{
        position: "fixed",
        display: "flex",
        justifyContent: "center",
        alignItems: "center",
        width: "100%",
        height: "100%",
        inset: 0,
        backgroundColor: "rgba(255,255,255,0.5)"
      }}
    >
      <CircularProgress size={size} thickness={thickness} color={color} />
    </Box>
  );
};

export default CircularLoader;
