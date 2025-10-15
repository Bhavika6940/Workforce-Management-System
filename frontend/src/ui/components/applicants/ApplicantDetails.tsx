import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { clearSelectedApplicant } from "../../../application/features/applicant/applicantSlice";
import { Box, Paper, Alert, Typography } from "@mui/material";
import { useAppDispatch, useAppSelector } from "../../../application/store/hook";
import { fetchDownloadResume, fetchViewResume } from "../../../application/features/resume/resumeThunk";
import { useAppSnackbar } from "../../../application/hooks/useAppSnackbar";
import { fetchDownloadCoverLetter, fetchViewCoverLetter } from "../../../application/features/coverLetter/coverLetterThunk";
import { useApplicantActions } from "../../../application/hooks/applicant";
import Grid from "@mui/material/Grid";
import CircularLoader from "../common/circularLoader/CircularLoader";
import ButtonLink from "../common/buttonLink/ButtonLink";
import Button from "../common/button/Button";
import { useAuthorization } from "../../../application/hooks/useAuthorization";
import { PERMISSIONSCONSTANT } from "../../../domain/shared/constants";

export interface ApplicantDetailsProps {
    id: string;
}

const ApplicantDetails: React.FC<ApplicantDetailsProps> = ({ id }) => {

    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    
    const { showMessage } = useAppSnackbar();
    const { fetchApplicant } = useApplicantActions();
    const { hasPermissions } = useAuthorization();
    const { selectedApplicant, loading, error, message } = useAppSelector((state) => state.applicant);
    
    //View and Download Resume
    const handleViewResume = async (id: number) => {
        const result = await dispatch(fetchViewResume(String(id)));
        if (fetchViewResume.fulfilled.match(result)) {
            showMessage(result.payload as string, "success");
        } 
        else 
        {
            showMessage(result.payload as string, "error");
        }
    };

    const handleDownloadResume = async (id: number) => {
        const result = await dispatch(fetchDownloadResume(String(id)));
        if (fetchDownloadResume.fulfilled.match(result)) {
            showMessage(result.payload as string, "success");
        } 
        else {
            showMessage(result.payload as string, "error");
        }
    };

    //View and Dowload Cover Letter
    const handleViewCoverLetter = async (id: number) => {
        const result = await dispatch(fetchViewCoverLetter(String(id)));
        if (fetchViewCoverLetter.fulfilled.match(result)) {
            showMessage(result.payload as string, "success");
        } 
        else 
        {
            showMessage(result.payload as string, "error");
        }
    };

    const handleDownloadCoverLetter = async (id: number) => {
        const result = await dispatch(fetchDownloadCoverLetter(String(id)));
        if (fetchDownloadCoverLetter.fulfilled.match(result)) {
            showMessage(result.payload as string, "success");
        } 
        else {
            showMessage(result.payload as string, "error");
        }
    };

    useEffect(() => {
        if(id) {
            fetchApplicant(id);
        }
        return () => {
            dispatch(clearSelectedApplicant());
        };
    }, [dispatch, fetchApplicant, id]);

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

    if(!selectedApplicant) {
        return (
            <Box textAlign="center" mt={4}>
                <Alert severity="error">No applicant details available</Alert>
            </Box>
        )
    }

    const applicantDetails = [
        {label: "First Name", value: selectedApplicant.firstName},
        {label: "Middle Name", value: selectedApplicant.middleName},
        {label: "Last Name" , value: selectedApplicant.lastName},
        {label: "Email", value: selectedApplicant.email},
        {label: "Phone Number", value: selectedApplicant.phone},
        {label: "Alternate Phone Number", value: selectedApplicant.alternatePhone},
        {label: "Date of Birth", value: selectedApplicant.dob},
        {label: "PAN", value: selectedApplicant.pan},
        {label: "Identification Type", value: selectedApplicant.identification},
        {label: "Identification Number", value: selectedApplicant.identificationNumber},
        {label: "AddressLine1", value: selectedApplicant.addressLine1},
        {label: "AddressLine2", value: selectedApplicant.addressLine2},
        {label: "City", value: selectedApplicant.city},
        {label: "Other City", value: selectedApplicant.otherCity},
        {label: "Pin Code", value: selectedApplicant.pinCode},
        {label: "State", value: selectedApplicant.state},
        {label: "Other State", value: selectedApplicant.otherState},
        {label: "Country", value: selectedApplicant.country},
        {label: "Other Country", value: selectedApplicant.otherCountry},
        {label: "Technology Stack", value: selectedApplicant.technologyStack},
        {label: "Total Experience", value: selectedApplicant.totalExperience },
        {label: "Is Active", value: !!selectedApplicant.isActive ? "Yes" : "No"}
    ];

    return (
        <Box sx={{ px: 4, pb: 2 }}>
            <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }}>
                <Grid size={{ xs: 12, md: 6 }}>
                    <Grid container spacing={2}>
                        {applicantDetails.map((item) => (
                            <Grid size={{ xs: 12, md: 3}}>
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

                        <Grid container size={{ xs: 12, md: 12 }}>
                            {/* Resume view and download */}
                            <Grid size={{ xs: 12, md: 4 }}>
                                <Box>
                                    <Typography variant="subtitle2" color="text.secondary">
                                        Resume
                                    </Typography>
                                    <Grid container>
                                        <Grid size={{ xs: 12, md: 12 }}>
                                            {hasPermissions(PERMISSIONSCONSTANT.RESUME.VIEW) ?
                                            (
                                                <ButtonLink
                                                    label="View"
                                                    onClick={() => handleViewResume(selectedApplicant.id)}
                                                    variant="body1"
                                                    sx={{ color: "primary.main", fontWeight: "bold" }}
                                                />
                                            ) : (
                                                <ButtonLink
                                                    label="View Not Allowed"
                                                    onClick={() => { }}
                                                    variant="body1"
                                                    sx={{ color: "grey", fontWeight: "bold" }}
                                                />
                                            )
                                            }
                                        </Grid>
                                        <Grid size={{ xs: 12, md: 12 }}>
                                            {hasPermissions(PERMISSIONSCONSTANT.RESUME.DOWNLOAD) ? (
                                                <ButtonLink
                                                    label="Download"
                                                    onClick={() => handleDownloadResume(selectedApplicant.id)}
                                                    variant="body1"
                                                    sx={{ color: "primary.main", fontWeight: "bold" }}
                                                /> 
                                            ) : (
                                                <ButtonLink
                                                    label="Download Not Allowed"
                                                    onClick={() => { }}
                                                    variant="body1"
                                                    sx={{ color: "grey", fontWeight: "bold" }}
                                                />
                                            )
                                            }
                                        </Grid>   
                                    </Grid>           
                                </Box>
                            </Grid>

                            {/* Cover letter view and download  */}
                            <Grid size={{ xs: 12, md: 4 }}>
                                <Box>
                                    <Typography variant="subtitle2" color="text.secondary">
                                        Cover Letter
                                    </Typography>
                                    <Grid container>
                                        <Grid size={{ xs: 12, md: 12 }}>
                                            {hasPermissions(PERMISSIONSCONSTANT.COVERLETTER.VIEW) ?
                                                (
                                                    <ButtonLink
                                                        label="View"
                                                        onClick={() => handleViewCoverLetter(selectedApplicant.id)}
                                                        variant="body1"
                                                        sx={{ color: "primary.main", fontWeight: "bold" }}
                                                    />
                                                ) : (
                                                    <ButtonLink
                                                        label="View Not Allowed"
                                                        onClick={() => { }}
                                                        variant="body1"
                                                        sx={{ color: "grey", fontWeight: "bold" }}
                                                    />
                                                )
                                            }
                                        </Grid>
                                        <Grid size={{ xs: 12, md: 12 }}>
                                            {hasPermissions(PERMISSIONSCONSTANT.COVERLETTER.DOWNLOAD) ?
                                                (
                                                    <ButtonLink label="Download"
                                                        onClick={() => handleDownloadCoverLetter(selectedApplicant.id)}
                                                        variant="body1"
                                                        sx={{ color: "primary.main", fontWeight: "bold" }}
                                                    />
                                                ) : (
                                                    <ButtonLink
                                                        label="Download Not Allowed"
                                                        onClick={() => { }}
                                                        variant="body1"
                                                        sx={{ color: "grey", fontWeight: "bold" }}
                                                    />
                                                )
                                            }
                                        </Grid>
                                    </Grid>
                                </Box>
                            </Grid>
                        </Grid>
                    </Grid>

                    <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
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
                                onClick={() => navigate(`/applicants/edit/${selectedApplicant.id}`)}
                            />
                        }
                    </Box>
                </Grid>
            </Paper>
        </Box>
    );
};

export default ApplicantDetails;