import { Alert, Box, Container, Grid, Paper, Typography } from "@mui/material";
import { useDashbaordActions } from "../../../application/hooks/dashboard";
import CircularLoader from "../common/circularLoader/CircularLoader";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import { useEffect } from "react";
import { DashboardWidget } from "./DashboardWidget";

const Dashboard = () => {
    const dispatch = useAppDispatch();
    const { fetchDashboard } = useDashbaordActions();
    const { modules, loading, error, message } = useAppSelector((state) => state.dashboard);

    useEffect(() => {
        fetchDashboard();
    }, [dispatch, fetchDashboard]);

    if (loading) {
        return (
            <Box textAlign="center" mt={4}>
                <CircularLoader />
            </Box>
        );
    }

    if (error) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">{message}</Alert>
            </Box>
        );
    }

    return (
        <Container maxWidth="lg" sx={{ py: 4 }}>
            <Typography variant="h4" fontWeight="bold" sx={{ pb: 2 }}>
                Dashboard
            </Typography>
                <Grid container spacing={2}>
                        {modules.map((module) => (
                        <Paper elevation={3} sx={{ p: 3, borderRadius: 3, minHeight: 100 }}>
                            <DashboardWidget module={module} />
                        </Paper>
                    ))}
                </Grid>
        </Container>
    )
};

export default Dashboard;