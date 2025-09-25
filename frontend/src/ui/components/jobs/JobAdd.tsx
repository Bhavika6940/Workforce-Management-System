import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch } from '../../../application/store/hook';
import { createJob } from '../../../application/features/job/jobThunk';
import { useNavigate } from 'react-router-dom';
import { jobAddSchema, type JobAddFormData } from '../../../domain/validations/jobSchema';
import { Box, Grid, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import type { CreateJobDto } from '../../../domain/dto/job.dto';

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
        salary: '',
    }});

    const onSubmit = async (data: JobAddFormData) => {
        const payload : CreateJobDto = {
            ...data,
            salary: Number(data.salary)
        }
        const result = await dispatch(createJob(payload));
        if (createJob.fulfilled.match(result)) {
        showMessage(result.payload.message, "success");
        navigate('/jobs');
        }
        else {
        showMessage(result.payload as string, "error");
        }
    };

    return (
    <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} rowSpacing={1}>
                <Grid size={{ xs: 12, md: 12 }}>
                    <Typography variant="h5" sx={{ textAlign: "center"}}>
                        Job Details
                    </Typography>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="jobCode" control={control} label="Job Code" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="title" control={control} label="Title" required fullWidth />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="department" control={control} label="Department" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="location" control={control} label="Location" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="salary" control={control} label="Salary" required fullWidth/>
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
    </Box>       
    );
};

export default JobAdd;
