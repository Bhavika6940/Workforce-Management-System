import type React from "react";
import type { DashboardModulesDto } from "../../../domain/dto/dashboard.dto";
import { DashboardConstant } from "../../../domain/shared/constants";
import { Box, Grid, Typography } from "@mui/material";

export interface DashboardWidgetProps {
    module: DashboardModulesDto
}

export const DashboardWidget: React.FC<DashboardWidgetProps> = ({ module }) => {
    
    switch(module.name) {
        case DashboardConstant.TotalUsers :
            return (
                <Grid size={{ xs: 12, md: 12}}>
                    <Box>
                        <Typography variant="subtitle2" color="text.secondary">
                            {module.displayName}
                        </Typography>
                        <Typography variant="body1">
                            {(module.data as any).totalUsers}
                        </Typography>
                    </Box>
                </Grid>
            );

        case DashboardConstant.OpenJobs :
            return (
                <Grid size={{ xs: 12, md: 12}}>
                    <Box>
                        <Typography variant="subtitle2" color="text.secondary">
                            {module.displayName}
                        </Typography>
                        <Typography variant="body1">
                            {(module.data as any).openJobs}
                        </Typography>
                    </Box>
                </Grid>
            );

        case DashboardConstant.ApplicantEvaluations :
            return (
                <Grid size={{ xs: 12, md: 12}}>
                    <Box>
                        <Typography variant="subtitle2" color="text.secondary">
                            {module.displayName}
                        </Typography>
                        <Typography variant="body1">
                            {(module.data as any).applicantEvaluations}
                        </Typography>
                    </Box>
                </Grid>
            );

        case DashboardConstant.TotalApplicants :
            return (
                <Grid size={{ xs: 12, md: 12}}>
                    <Box>
                        <Typography variant="subtitle2" color="text.secondary">
                            {module.displayName}
                        </Typography>
                        <Typography variant="body1">
                            {(module.data as any).totalApplicants}
                        </Typography>
                    </Box>
                </Grid>
            );
        
        case DashboardConstant.PendingInterviews :
            return (
                <Grid size={{ xs: 12, md: 12}}>
                    <Box>
                        <Typography variant="subtitle2" color="text.secondary">
                            {module.displayName}
                        </Typography>
                        <Typography variant="body1">
                            {(module.data as any).pendingInterviews}
                        </Typography>
                    </Box>
                </Grid>
            );

        case DashboardConstant.UpcomingInterviews :
            return (
                <Grid size={{ xs: 12, md: 12}}>
                    <Box>
                        <Typography variant="subtitle2" color="text.secondary">
                            {module.displayName}
                        </Typography>
                        <Typography variant="body1">
                            {(module.data as any).upcomingInterviews}
                        </Typography>
                    </Box>
                </Grid>
            );
        
        default: 
            return (
                <Grid size={{ xs: 12, md: 12}}>
                    <Box>
                        <Typography variant="subtitle2" color="text.secondary">
                            {module.displayName}
                        </Typography>
                        <Typography variant="body1">
                            {JSON.stringify(module.data, null, 2)}
                        </Typography>
                    </Box>
                </Grid>
            )
    }
}