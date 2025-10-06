import { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { clearSelectedApplicantEvaluation } from "../../../application/features/applicantEvaluation/applicantEvaluationSlice";
import { Box, Paper, Alert, Typography, Grid } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";
import CircularLoader from "../common/circularLoader/CircularLoader";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";
import { useApplicantEvaluationActions } from "../../../application/hooks/applicantEvaluation";

const ApplicantEvaluationDetails = () => {
    const { id } = useParams<{ id: string}>();
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { hasPermissions } = useAuthorization();
    const { fetchApplicantEvaluation } = useApplicantEvaluationActions();
    const { selectedApplicantEvaluation, loading, error, message } = useAppSelector((state) => state.applicantEvaluation);

    useEffect(() => {
        if(id) {
            fetchApplicantEvaluation(id);
        }
        return () => {
            dispatch(clearSelectedApplicantEvaluation());
        };
    }, [dispatch, fetchApplicantEvaluation, id]);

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

    if(!selectedApplicantEvaluation) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">No applicantEvaluation details available</Alert>
            </Box>
        )
    }

    const applicantEvaluationDetails = [
        { label: 'Hiring Manager Name', value: selectedApplicantEvaluation.hiringManagerName},
        { label: 'Applicant Name', value: selectedApplicantEvaluation.applicantName},
        { label: 'Job Code', value: selectedApplicantEvaluation.jobCode},
        { label: 'Status', value: selectedApplicantEvaluation.status},
        { label: 'Rejection Reason', value: selectedApplicantEvaluation.rejectionReason || '-'},
        { label: "Is Active", value: !!selectedApplicantEvaluation.isActive ? "Yes" : "No"}
    ];

    return (
        <Box  sx={{ p: 4 }}>
            <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }}>
                <Grid size={{ xs: 12, md: 6 }}>
                    <Grid>
                        <Typography variant="subtitle1" color="text.primary" sx={{ pb: 3 }}>ApplicantEvaluation Details</Typography>
                    </Grid>
                    <Grid container spacing={2}>
                        {applicantEvaluationDetails.map((item) => (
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
                    </Grid>
                    <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                        <Button 
                            label="Back to List" 
                            styleType="outlined" 
                            variant="primary" 
                            type="button" 
                            onClick={() => navigate(`/applicantEvaluations`)}    
                        />
                        {hasPermissions(PERMISSIONSCONSTANT.APPLICANTEVALUATION.UPDATE) &&
                            <Button
                                label="Edit"
                                styleType="contained"
                                variant="primary"
                                type="button"
                                onClick={() => navigate(`/applicantEvaluations/edit/${selectedApplicantEvaluation.id}`)}
                            />
                        }
                    </Box>
                </Grid>
            </Paper>
        </Box>
    );
};

export default ApplicantEvaluationDetails;