import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch } from '../../../application/store/hook';
import { createJob } from '../../../application/features/job/jobThunk';
import { useNavigate } from 'react-router-dom';
import { jobAddSchema, type JobAddFormData } from '../../../domain/validations/jobSchema';
import { Box, Grid, Paper, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';

const JobAdd = () => {

  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  
  const { showMessage } = useAppSnackbar();
  const { control, handleSubmit } = useForm<JobAddFormData>({ resolver: zodResolver(jobAddSchema),
    defaultValues: {
        jobCode: '',
        title: '',
        department: '',
        location: '',
        jobDescription: '',
        salary: 0.0,
  }});

  const onSubmit = async (data: JobAddFormData) => {
    const result = await dispatch(createJob(data)).unwrap();
    if (result.success) {
      showMessage(result.message, "success");
      navigate('/jobs');
    }
    else {
      showMessage(result.message, "error");
    }
  };

  return (
       <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, min: "100%", maxWidth: 800, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                Job Details
            </Typography>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2}>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="jobCode" control={control} label="Job Code" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="title" control={control} label="Title" required fullWidth />
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="department" control={control} label="Department" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="location" control={control} label="Location" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="salary" control={control} label="Salary" type="number" required fullWidth/>
                    </Grid>
                    <Grid size={12}>
                        <ControlledInput name="jobDescription" control={control} label="Job Description" multiline={true} rows={4} required fullWidth/>
                    </Grid>
                </Grid>   
                <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                    <Button label="Back to List" styleType="outlined" variant="primary" type="button" 
                        onClick={() => navigate(`/jobs`)}    
                    />
                    <Button label="Save" styleType="contained" variant="primary" type="submit" />
                </Box>  
            </form>
        </Paper>
    </Box>       

  );
};

export default JobAdd;
