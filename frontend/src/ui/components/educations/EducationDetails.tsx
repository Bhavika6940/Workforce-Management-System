import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { clearEducationByApplicantId } from "../../../application/features/education/educationSlice";
import { Box, Typography, Grid, Paper } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import Button from "../common/button/Button";
import { useEducationActions } from "../../../application/hooks/education";
import CircularLoader from "../common/circularLoader/CircularLoader";
import type { GetEducationDto } from "../../../domain/dto/education.dto";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";
import { useAuthorization } from "../../../application/hooks/useAuthorization";

export interface EducationDetailsProps {
    id: string;
}

const EducationDetails: React.FC<EducationDetailsProps> = ({ id }) => {
    
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const { hasPermissions } = useAuthorization();
    const { fetchByApplicantId }  = useEducationActions();
    const { educationByApplicantId, loading } = useAppSelector((state) => state.education);

    useEffect(() => {
        if(id) {
            fetchByApplicantId(id);
        }
        return () => {
            dispatch(clearEducationByApplicantId());
        };
    }, [dispatch, fetchByApplicantId, id]);

    if(loading) {
        return (
            <Box textAlign="center" mt={4}>
                <CircularLoader />
            </Box>
        );
    }

    const allEducationDetails: GetEducationDto[] = educationByApplicantId;
    
    return (   
    <Box sx={{ px: 4, pb: 2 }}>
        {allEducationDetails.length === 0 ? (
         <Grid size={{ xs: 12, md: 12 }} sx={{ textAlign: "center" }}>
            <Box sx={{ p: 4 }}>
                <Typography variant="body1" color="textSecondary">
                    No education details available for applicant.
                </Typography>
            </Box>
        </Grid>
        ) : (
        <Grid container sx={{ p: 0 }}>
            {allEducationDetails.map((edu) => {
                const educationDetails = [
                    { label: "Education Type", value: edu.educationType },
                    { label: "Specialization", value: edu.specialization },
                    { label: "School / Institute Name", value: edu.schoolOrInstituteName },
                    { label: "Board / University", value: edu.boardOrUniversity },
                    { label: "Percentage", value: edu.percentage },
                    { label: "CGPA", value: edu.cgpa },
                    { label: "Grade", value: edu.grade },
                    { label: "Start Date", value: new Date(edu.startDate).toLocaleDateString() },
                    { label: "End Date", value: new Date(edu.endDate).toLocaleDateString() },
                ];

                return (
                <Grid sx={{ pb: 2 }} size={{ xs: 12, md: 12 }}>
                    <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }}>
                        <Typography variant="h6" gutterBottom>
                            {edu.educationType}
                        </Typography>
                        <Grid container spacing={2}>
                            {educationDetails.map((item) => (
                                <Grid size={{ xs: 12, md: 4 }}>
                                <Box>
                                <Typography variant="subtitle2" color="text.secondary">
                                    {item.label}
                                </Typography>
                                <Typography variant="body1">{item.value}</Typography>
                                </Box>
                            </Grid>
                            ))}
                        </Grid>
                    </Paper>
                </Grid>
                );
            })}
            <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center", width: "100%" }}>
                <Button 
                    label="Back to List" 
                    styleType="outlined" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/applicants`)}    
                />
                {hasPermissions(PERMISSIONSCONSTANT.APPLICANT.EDIT) &&
                <Button 
                    label="Edit" 
                    styleType="contained" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/applicants/edit/${id}`)}
                />
                }
            </Box>
        </Grid>
        )}
    </Box>
    );
};

export default EducationDetails;