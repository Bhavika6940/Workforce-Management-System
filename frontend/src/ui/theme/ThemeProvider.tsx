import React, { type ReactNode } from "react";
import { ThemeProvider as MuiThemeProvider } from '@mui/material/styles';
import { CssBaseline } from '@mui/material';
import theme from "./theme";

interface ThemeProviderProps {
  children: ReactNode;
}

const ThemeProvider = ({ children } : ThemeProviderProps) => (
    <MuiThemeProvider theme={theme}>
        <CssBaseline />
        { children }
    </MuiThemeProvider>
);

export default ThemeProvider;