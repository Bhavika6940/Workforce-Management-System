import { createTheme } from "@mui/material/styles";

const theme = createTheme({
    components: {
        MuiButton: {
            styleOverrides: {
                root: {
                    borderRadius: "8px",
                    textTransform: "none",
                    padding: "8px 16px"
                }
            }
        },
        MuiTextField: {
             styleOverrides: {
                root: {
                    marginBottom: "1rem",
                    "& .MuiOutlinedInput-root": {
                        borderRadius: "8px",
                        minheight: 40
                    },
                    "& .MuiOutlinedInput-input": {
                        padding: "8px 12px"
                    },
                     "& .MuiInputBase-root.Mui-disabled": {
                        backgroundColor: '#f5f5f5', 
                        color: 'rgba(0, 0, 0, 0.6)', 
                    },
                    "& .MuiOutlinedInput-notchedOutline": {
                        borderColor: '#ccc', 
                    } 
                }
            }
        },
        MuiTypography: {
            styleOverrides: {
                root: {
                    fontFamily: "Arail, sans-serif",
                }
            }
        },
        MuiPagination:{
            styleOverrides: {
                root: {
                    display: "flex",
                    justifyContent: "center",
                    marginTop: "1rem"
                },
                ul: {
                    "& .MuiPaginationItem-root": {
                        borderRadius: "50%",
                        fontSize: "0.875rem",
                        "& .Mui-selected": {
                            backgroundColor: "#1976d2",
                        }
                    }
                }
            }
        },
        MuiModal: {
            styleOverrides: {
                root: {
                    display: "flex",
                    alignItems: "center",
                    justifyContent: "center"
                }
            }
        },
        MuiPaper: {
            styleOverrides: {
                root: {
                    borderRadius: "8px",
                    padding: "2px"
                }
            }
        },
        MuiSelect: {
            styleOverrides: {
                select: {
                    borderRadius: "8px",
                    padding: '9px 16px',
                }
            },
        },
        MuiFormHelperText: {
            styleOverrides: {
                root: {
                    marginLeft: 0, 
                },
            },
        },
        MuiAccordionSummary: {
            styleOverrides: {
                root: {
                    // backgroundColor: 'primary.main',
                    color: 'primary.main'
                },
            },
        },
        MuiGrid: {
            styleOverrides: {
                root: {
                    '&.textAlignResponsive': {
                        textAlign: 'left',
                        '@media (min-width:600px)': {
                            textAlign: 'right',
                        },
                    },
                },
            },
        },
    },
    palette: {
        primary: {
            main: "#1976d2"
        },
        secondary: {
            main: "#9c27b0"
        },
        error: {
            main: "#d32f2f"
        }
    },
    typography: {
        fontFamily: "Arial, sans-serif",
        h6: {
            fontWeight: 600,
        }
    }
});

export default theme;