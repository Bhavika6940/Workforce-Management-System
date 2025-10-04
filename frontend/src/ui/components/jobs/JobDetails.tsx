import { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { clearSelectedJob } from "../../../application/features/job/jobSlice";
import { Box, Paper, Alert, Typography, Grid } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";
import CircularLoader from "../common/circularLoader/CircularLoader";
import { useJobActions } from "../../../application/hooks/job";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";

const JobDetails = () => {
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { id } = useParams<{ id: string}>();

    const { fetchJob } = useJobActions(); 
    const { hasPermissions } = useAuthorization();
    const { selectedJob, loading, error, message } = useAppSelector((state) => state.job);

    useEffect(() => {
        if(id) {
            fetchJob(id);
        }
        return () => {
            dispatch(clearSelectedJob());
        };
    }, [dispatch, fetchJob, id]);

    if(loading) {
        return (
            <Box textAlign="center" mt={4}>
                <CircularLoader />
            </Box>
        );
    }

    if(error) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">{message}</Alert>
            </Box>
        );
    }

    if(!selectedJob) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">No job details available</Alert>
            </Box>
        )
    }

    const jobDetails = [
        {label: "ID", value: selectedJob.id},
        {label: "Job Code", value: selectedJob.jobCode},
        {label: "Title", value: selectedJob.title},
        {label: "Department" , value: selectedJob.department},
        {label: "Location", value: selectedJob.location},
        {label: "Salary", value: selectedJob.salary },
        {label: "Status", value: selectedJob.status },
        {label: "Is Active", value: !!selectedJob.isActive ? "Yes" : "No"}
    ];

    return (
        <Box  sx={{ p: 4 }}>
            <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }}>
                <Grid size={{ xs: 12, md: 6 }}>
                    <Grid>
                        <Typography variant="subtitle1" color="text.primary" sx={{ pb: 3 }}>Job Details</Typography>
                    </Grid>
                    <Grid container spacing={2}>
                        {jobDetails.map((item) => (
                           <Grid size={{ xs: 12, md: 4 }}>
                                <Box>
                                    <Typography variant="subtitle2" color="text.secondary">
                                        {item.label}
                                    </Typography>
                                    <Typography variant="body1">
                                        {item.value}
                                    </Typography>
                                </Box>
                            </Grid>
                        ))}
                        <Grid size={{ xs: 12, md: 12 }}>
                            <Box>
                                <Typography variant="subtitle2" color="text.secondary">
                                    Job Description
                                </Typography>
                                <Typography variant="body1">
                                    {selectedJob?.jobDescription}
                                </Typography>
                            </Box>                                          
                        </Grid>
                    </Grid>
                    <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                    <Button 
                        label="Back to List" 
                        styleType="outlined" 
                        variant="primary" 
                        type="button" 
                        onClick={() => navigate(`/jobs`)}    
                    />
                    {hasPermissions(PERMISSIONSCONSTANT.JOB.EDIT) &&
                        <Button
                            label="Edit"
                            styleType="contained"
                            variant="primary"
                            type="button"
                            onClick={() => navigate(`/jobs/edit/${selectedJob.id}`)}
                        />
                    }               
                    </Box>
                </Grid>
            </Paper>
        </Box>
    );
};

export default JobDetails;