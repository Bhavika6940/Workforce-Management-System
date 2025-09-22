import { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { fetchJob } from "../../../application/features/job/jobThunk";
import { clearSelectedJob } from "../../../application/features/job/jobSlice";
import { Box, Paper, CircularProgress, Alert, Typography, Grid } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";

const JobDetails = () => {
    const { id } = useParams<{ id: string}>();
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { selectedJob, loading, error, message } = useAppSelector((state) => state.job);

    useEffect(() => {
        if(id) {
            dispatch(fetchJob(id));
        }
        return () => {
            dispatch(clearSelectedJob());
        };
    }, [id, dispatch]);

    if(loading) {
        return (
            <Box textAlign="center" mt={4}>
                <CircularProgress />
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
        {label: "Description", value: selectedJob.jobDescription },
        {label: "Salary", value: selectedJob.salary },
        {label: "Status", value: selectedJob.status },
        {label: "Is Active", value: !!selectedJob.isActive ? "Yes" : "No"}
    ];

    return (
    <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, width: 550, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                Job Details
            </Typography>
            
            {jobDetails.map((item) => (
                <Grid container spacing={2} columns={12}>
                    <Grid size={4}>
                        <Typography>{item.label}:</Typography>
                    </Grid>
                    <Grid size={8}>
                        <Typography sx={{ fontWeight:"bold" }}>{item.value}</Typography>
                    </Grid>
                </Grid>
            ))}

            <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                <Button 
                    label="Back to List" 
                    styleType="outlined" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/jobs`)}    
                />
                <Button 
                    label="Edit" 
                    styleType="contained" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/jobs/edit/${selectedJob.id}`)}
                />
            </Box>
        </Paper>
    </Box>
    );
};

export default JobDetails;