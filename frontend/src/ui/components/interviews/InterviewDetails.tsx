import { useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { clearSelectedInterview } from "../../../application/features/interview/interviewSlice";
import { Box, Paper, Alert, Typography, Grid } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";
import { useInterviewActions } from "../../../application/hooks/interview";
import CircularLoader from "../common/circularLoader/CircularLoader";
import type { RequestInterviewScheduleDto } from "../../../domain/dto/interview.dto";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";
import { useAuthorization } from "../../../application/hooks/useAuthorization";

const InterviewDetails = () => {
    const { id, roundNumber } = useParams<{ id: string; roundNumber: string}>();
    const { fetchInterview }  = useInterviewActions();
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { hasPermissions } = useAuthorization();
    const { selectedInterview, loading, error, message } = useAppSelector((state) => state.interview);

    useEffect(() => {
        const requestDto : RequestInterviewScheduleDto = {
                id: Number(id),
                interviewRoundNumber: Number(roundNumber)
        };
        
        if(requestDto) {
            fetchInterview(requestDto);
        }
        return () => {
            dispatch(clearSelectedInterview());
        };
    }, [dispatch, fetchInterview, id, roundNumber]);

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

    if(!selectedInterview) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">No interview details available</Alert>
            </Box>
        )
    }

    const interviewRound = selectedInterview.interviewRounds.flatMap((round: any) => ({
        //Interview round fields
        interviewRoundId: round.id,
        interviewerName: round.interviewerName,
        interviewRoundNumber: round.interviewRoundNumber,
        interviewerId: round.interviewerId,
        interviewStartDateFormatted: round.interviewStartDateFormatted, 
        interviewEndDateFormatted: round.interviewEndDateFormatted, 
        interviewDetails: round.interviewDetails,
        feedback: round.feedback,
        rating: round.rating,
        status: round.status,
    }));

    const interviewDetails = [
        {label: "Applicant Name", value: selectedInterview.applicantName},
        {label: "Job Code", value: selectedInterview.jobCode},
        {label: "Interviewer Name" , value: interviewRound[0]?.interviewerName},
        {label: "Interview Round Number", value: interviewRound[0]?.interviewRoundNumber},
        {label: 'Interview Start Date', value: interviewRound[0]?.interviewStartDateFormatted },
        {label: 'Interview End Date', value: interviewRound[0]?.interviewEndDateFormatted },
        {label: "Interview Details", value: interviewRound[0]?.interviewDetails},
        {label: "Feedback", value: interviewRound[0]?.feedback ?? "-"},
        {label: "Rating", value: interviewRound[0]?.rating ?? "-"},
        {label: "Status", value: interviewRound[0]?.status ?? "-"}
    ];

    return (
        <Box  sx={{ p: 4 }}>
            <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }}>
                <Grid size={{ xs: 12, md: 6 }}>
                    <Grid>
                        <Typography variant="subtitle1" color="text.primary" sx={{ pb: 3 }}>Interview Details</Typography>
                    </Grid>
                    <Grid container spacing={2}>
                        {interviewDetails.map((item) => (
                            <Grid size={{ xs: 12, md: 4}}>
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
                            onClick={() => navigate(`/interviews`)}    
                        />
                        {hasPermissions(PERMISSIONSCONSTANT.INTERVIEWSCHEDULE.UPDATE) &&
                            <Button 
                                label="Edit" 
                                styleType="contained" 
                                variant="primary" 
                                type="button" 
                                onClick={() => navigate(`/interviews/edit/${selectedInterview.id}/${selectedInterview.interviewRounds[0]?.interviewRoundNumber}`)}
                            />
                        }
                    </Box>
                </Grid>
            </Paper>
        </Box>
    );
};

export default InterviewDetails;