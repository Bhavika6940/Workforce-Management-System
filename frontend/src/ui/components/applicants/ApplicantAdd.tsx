import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch } from '../../../application/store/hook';
import { createApplicant } from '../../../application/features/applicant/applicantThunk';
import { useNavigate } from 'react-router-dom';
import { applicantAddSchema, type ApplicantAddFormData } from '../../../domain/validations/applicantSchema';
import { Box, Grid, Paper, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import ControlledInputFileUpload from '../common/inputFileUpload/ControlledInputFileUpload';

const ApplicantAdd = () => {

  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  
  const { showMessage } = useAppSnackbar();
  const { control, handleSubmit, watch } = useForm<ApplicantAddFormData>({ resolver: zodResolver(applicantAddSchema),
    defaultValues: {
        firstName: '',
        middleName: '', 
        lastName: '',
        email: '',
        phone: '',
        technologyStack: '',
        totalExperience: 0,
        resume: undefined,
        coverLetter: undefined
  }});

  const selectedResumeFile = watch('resume');
  const selectedCoverLetterFile = watch('coverLetter');

  const onSubmit = async (data: ApplicantAddFormData) => {
    const formData = new FormData();
    formData.append("firstName", data.firstName);
    formData.append("middleName", data.middleName ?? '');
    formData.append("lastName", data.lastName);
    formData.append("email", data.email);
    formData.append("phone", data.phone);
    formData.append("technologyStack", data.technologyStack);
    formData.append("totalExperience", data.totalExperience.toString());
    if (data.resume) {
        formData.append("resume", data.resume);
    }

    if (data.coverLetter) {
        formData.append("coverLetter", data.coverLetter);
    }

    const result = await dispatch(createApplicant(formData));
    if (createApplicant.fulfilled.match(result)) {
      showMessage(result.payload.message, "success");
      navigate('/applicants');
    }
    else {
      showMessage(result.payload as string, "error");
    }
  };

  return (
       <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, min: "100%", maxWidth: 800, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                Applicant Details
            </Typography>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2}>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="firstName" control={control} label="First Name" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="middleName" control={control} label="Middle Name" fullWidth />
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="lastName" control={control} label="Last Name" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="email" control={control} label="Email" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="phone" control={control} label="Phone Number" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="totalExperience" control={control} label="Total Experience" type="number" fullWidth/>
                    </Grid>
                    <Grid size={12}>
                        <ControlledInput name="technologyStack" control={control} label="Technology Stack" multiline={true} rows={2} required fullWidth/>
                    </Grid>
                </Grid>   
                    <Grid container rowSpacing={1} spacing={2}>
                        <Grid size={{ xs: 12, md: 12 }}>
                            <ControlledInputFileUpload name="resume"control={control} label="Upload Resume" accept=".pdf,.docx" multiple={false}/>
                            {selectedResumeFile && (
                                <Typography variant="body2" sx={{ pt: 1 }}>
                                    Uploaded Resume File: {selectedResumeFile.name}
                                </Typography>
                            )}
                        </Grid>
                        <Grid size={{ xs: 12, md: 12 }} >
                            <ControlledInputFileUpload name="coverLetter"control={control} label="Upload Cover Letter" accept=".pdf,.docx" multiple={false}/>
                            {selectedCoverLetterFile && (
                                <Typography variant="body2" sx={{ pt: 1 }}>
                                    Uploaded Cover Letter File: {selectedCoverLetterFile.name}
                                </Typography>
                            )}
                        </Grid>
                    </Grid>
                <Box gap={1} sx={{ pt: 3, display: "flex", justifyContent: "center", alignItems:"center"}}>
                    <Button label="Back to List" styleType="outlined" variant="primary" type="button" 
                        onClick={() => navigate(`/applicants`)}    
                    />
                    <Button label="Save" styleType="contained" variant="primary" type="submit" />
                </Box>  
            </form>
        </Paper>
    </Box>       

  );
};

export default ApplicantAdd;
