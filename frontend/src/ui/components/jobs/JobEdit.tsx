import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate, useParams } from 'react-router-dom';
import  { jobEditSchema, type JobEditFormData } from '../../../domain/validations/jobSchema';
import { Box, Grid, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import { clearSelectedJob } from '../../../application/features/job/jobSlice';
import ControlledCheckbox from '../common/checkbox/ControlledCheckbox';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useJobActions } from '../../../application/hooks/job';

const JobEdit = () => {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { id } = useParams<{ id: string}>();

    const { showMessage } = useAppSnackbar();
    const { fetchJob, updateJob } = useJobActions(); 
    const { selectedJob } = useAppSelector((state) => state.job);
    const { control, handleSubmit, reset } = useForm<JobEditFormData>({ resolver: zodResolver(jobEditSchema),
        defaultValues: {
        id: 0,
        jobCode: '',
        title: '',
        department: '',
        location: '',
        jobDescription: '',
        salary: '',
    }});

    const onSubmit = async (data: JobEditFormData) => {
        const result = await updateJob(data);
            if (result.success) {
                showMessage(result.message, "success");
                navigate('/jobs');
            }
            else {
                showMessage(result.message, "error");
            }
    };

    useEffect(() => {
        if(id) {
            fetchJob(id);
        }
        return () => {
            dispatch(clearSelectedJob());
        };
    }, [dispatch, fetchJob, id]);

    useEffect(() => {
        if(selectedJob) {
            reset({
                id: selectedJob.id,
                jobCode: selectedJob.jobCode,
                title: selectedJob.title,
                department: selectedJob.department,
                location: selectedJob.location,
                jobDescription: selectedJob.jobDescription,
                salary: String(selectedJob.salary),
                isActive: selectedJob.isActive,
            })
        }
    }, [selectedJob, reset]);

    return (
    <Box sx={{ px: 8, py: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} rowSpacing={1}>
                <Grid container spacing={2}>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <Typography variant="h5" sx={{ textAlign: "center"}}>
                            Job Details
                        </Typography>
                    </Grid>
                    <Grid size={{ xs: 12, md: 4 }} sx={{display: 'none' }}>
                        <ControlledInput name="id" control={control} label="ID" required disabled fullWidth type="hidden" />
                    </Grid>
                   <Grid size={{ xs: 12, md: 4 }}>
                        <ControlledInput name="jobCode" control={control} label="Job Code" disabled required fullWidth/>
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
                    <Grid size={{ xs: 12, md: 12 }}>
                        <ControlledInput name="jobDescription" control={control} label="Job Description" multiline={true} rows={3} required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 12}}>
                        <ControlledCheckbox name="isActive" control={control} label="Is Active"/>
                    </Grid>
                </Grid>  
            </Grid>

            <Box gap={1} sx={{ pt: 3, display: "flex", justifyContent: "center", alignItems:"center"}}>
                <Button label="Back to List" styleType="outlined" variant="primary" type="button" 
                    onClick={() => navigate(`/jobs`)}    
                />
                <Button label="Save" styleType="contained" variant="primary" type="submit" />
            </Box>  
        </form>
    </Box>
    );
};

export default JobEdit;