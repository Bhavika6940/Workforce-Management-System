import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useNavigate } from 'react-router-dom';
import { applicantAddSchema, type ApplicantAddFormData } from '../../../domain/validations/applicantSchema';
import { Box, Grid, Typography } from '@mui/material';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useApplicantActions } from '../../../application/hooks/applicant';
import ControlledInputFileUpload from '../common/inputFileUpload/ControlledInputFileUpload';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';

const ApplicantAdd = () => {
  const navigate = useNavigate();
  
  const { showMessage } = useAppSnackbar();
  const { createApplicant } = useApplicantActions();
  const { control, handleSubmit, watch } = useForm<ApplicantAddFormData>({ resolver: zodResolver(applicantAddSchema),
    defaultValues: {
        firstName: '',
        middleName: '', 
        lastName: '',
        email: '',
        phone: '',
        alternatePhone: '',
        technologyStack: '',
        totalExperience: '0',
        resume: undefined,
        coverLetter: undefined
  }});

  const selectedResumeFile = watch('resume');
  const selectedCoverLetterFile = watch('coverLetter');

  const onSubmit = async (data: ApplicantAddFormData) => {
    const result = await createApplicant(data);
    if (result.success) {
        showMessage(result.message, "success");
        navigate('/applicants');
    }
    else {
        showMessage(result.message as string, "error");
    }
  };

  return (
    <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} rowSpacing={1}>
                <Grid size={{ xs: 12, md: 12 }} alignItems="center" textAlign="center">
                    <Typography variant="h5">Add Applicant</Typography>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="firstName" control={control} label="First Name" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="middleName" control={control} label="Middle Name" fullWidth />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="lastName" control={control} label="Last Name" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="email" control={control} label="Email" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="phone" control={control} label="Phone Number" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="alternatePhone" control={control} label="Alternate Phone Number" fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="totalExperience" control={control} label="Total Experience" fullWidth/>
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
    </Box>       
  );
};

export default ApplicantAdd;
