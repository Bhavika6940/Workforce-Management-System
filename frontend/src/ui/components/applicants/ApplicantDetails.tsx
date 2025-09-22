import { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { fetchApplicant } from "../../../application/features/applicant/applicantThunk";
import { clearSelectedApplicant } from "../../../application/features/applicant/applicantSlice";
import { Box, Paper, CircularProgress, Alert, Typography, Grid } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";

const ApplicantDetails = () => {
    const { id } = useParams<{ id: string}>();
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { selectedApplicant, loading, error, message } = useAppSelector((state) => state.applicant);

    useEffect(() => {
        if(id) {
            dispatch(fetchApplicant(id));
        }
        return () => {
            dispatch(clearSelectedApplicant());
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

    if(!selectedApplicant) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">No applicant details available</Alert>
            </Box>
        )
    }

    const applicantDetails = [
        {label: "ID", value: selectedApplicant.id},
        {label: "First Name", value: selectedApplicant.firstName},
        {label: "Middle Name", value: selectedApplicant.middleName},
        {label: "Last Name" , value: selectedApplicant.lastName},
        {label: "Email", value: selectedApplicant.email},
        {label: "Phone", value: selectedApplicant.phone},
        {label: "Technology Stack", value: selectedApplicant.technologyStack},
        {label: "Total Experience", value: selectedApplicant.totalExperience },
        {label: "Is Active", value: !!selectedApplicant.isActive ? "Yes" : "No"}
    ];

    return (
    <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, width: 550, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                Applicant Details
            </Typography>
            
            {applicantDetails.map((item) => (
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
                    onClick={() => navigate(`/applicants`)}    
                />
                <Button 
                    label="Edit" 
                    styleType="contained" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/applicants/edit/${selectedApplicant.id}`)}
                />
            </Box>
        </Paper>
    </Box>
    );
};

export default ApplicantDetails;