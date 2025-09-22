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

const ApplicantAdd = () => {

  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  
  const { showMessage } = useAppSnackbar();
  const { control, handleSubmit } = useForm<ApplicantAddFormData>({ resolver: zodResolver(applicantAddSchema),
    defaultValues: {
        firstName: '',
        middleName: '',
        lastName: '',
        email: '',
        phone: '',
        technologyStack: '',
        totalExperience: 0,
  }});

  const onSubmit = async (data: ApplicantAddFormData) => {
    const result = await dispatch(createApplicant(data)).unwrap();
    if (result.success) {
      showMessage(result.message, "success");
      navigate('/applicants');
    }
    else {
      showMessage(result.message, "error");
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
                        <ControlledInput name="totalExperience" control={control} label="Total Experience" type="number" required fullWidth/>
                    </Grid>
                    <Grid size={12}>
                        <ControlledInput name="technologyStack" control={control} label="Technology Stack" multiline={true} rows={2} required fullWidth/>
                    </Grid>
                </Grid>   
                <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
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
