import { useForm } from 'react-hook-form';
import { useEffect, useState } from 'react';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate } from 'react-router-dom';
import { interviewAddSchema, type InterviewAddFormData } from '../../../domain/validations/interviewSchema';
import { Box, Grid, Typography } from '@mui/material';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useInterviewActions } from '../../../application/hooks/interview';
import { fetchAllEvaluatedApplicants } from '../../../application/features/applicantEvaluation/applicantEvaluationThunk';
import { useUserActions } from '../../../application/hooks/user';
import Button from '../common/button/Button';
import ControlledSelect from '../common/select/ControlledSelect';
import ControlledDateTimePicker from '../common/dateTimePicker/ControlledDateTimePicker';
import ControlledInput from '../common/input/ControlledInput';
import { MAX_INTERVIEW_SCHEDULE_TIME, RoleConstant } from '../../../domain/shared/constants';
import type { GetJobDto } from '../../../domain/dto/job.dto';

const InterviewAdd = () => {

    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const { showMessage } = useAppSnackbar();
    const { createInterview } = useInterviewActions();
    const { fetchUsersByRoles } = useUserActions();
    const { allUsersByRoles } = useAppSelector((state) => state.user);
    const { evaluatedApplicants } = useAppSelector((state) => state.applicantEvaluation);
    const { control, handleSubmit, setValue, watch  } = useForm<InterviewAddFormData>({
        resolver: zodResolver(interviewAddSchema),
        defaultValues: {
            applicantId: 0,
            jobId: 0,
            interviewerId: 0,
            interviewDetails: '',
        }
    });

    const[job, setJob] = useState<GetJobDto>();
    const startDate = watch('interviewStart');
    const selectedApplicantId = watch('applicantId');

    //Same validation added in schema as well if you change here then change in schema as well 
    const maxEndDate = startDate ? new Date(startDate.getTime() + MAX_INTERVIEW_SCHEDULE_TIME) : undefined; 

    const onSubmit = async (data: InterviewAddFormData) => {
        const result = await createInterview(data);
        if(result.success){
            showMessage(result.message, "success");
            navigate('/interviews');
        }
        else {
            showMessage(result.message, "error");
        }
    };
    
    useEffect(() => {
        fetchUsersByRoles([RoleConstant.Interviewer]);
        dispatch(fetchAllEvaluatedApplicants());
    }, [dispatch, fetchUsersByRoles]);

    useEffect(() => {
        if (selectedApplicantId) {
            const mapping = evaluatedApplicants.find((a) => a.applicantId === selectedApplicantId)
            if (mapping) {
                setValue("jobId", mapping.job.id);
                setJob(mapping.job)
            }
        }
    }, [ dispatch, setValue, setJob, selectedApplicantId, evaluatedApplicants])

    return (
        <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2} rowSpacing={1}>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <Typography variant="h5" sx={{ pb: 2, textAlign: "center" }}>
                            Schedule Interview
                        </Typography>
                    </Grid>
                    <Grid size={{ xs: 12, md: 4 }}>
                        <ControlledSelect name="applicantId" control={control} label="Applicant" id="applicantId-select"
                            options={evaluatedApplicants.map((applicant) => ({ label: applicant.applicantName, value: applicant.applicantId }))}
                        />
                    </Grid>
                    {selectedApplicantId !== 0 && job &&
                        <Grid size={{ xs: 12, md: 4 }}>
                            <ControlledSelect name="jobId" control={control} label="Job Code" id="jobId-select" disabled
                                options={[{ label: job.jobCode, value: job.id }]}
                            />
                        </Grid>
                    }
                    <Grid size={{ xs: 12, md: 4 }}>
                        <ControlledSelect name="interviewerId" control={control} label="Interviewer" id="interviewerId-select"
                            options={allUsersByRoles.map((user) => ({ label: user.fullName, value: user.id }))}
                        />
                    </Grid>   
                        <Grid size={{ xs: 12, md: 4 }}>
                            <ControlledDateTimePicker
                                name="interviewStart"
                                control={control}
                                label="Interview Start Date"
                                required
                            />
                        </Grid>
                        <Grid size={{ xs: 12, md: 4 }}>
                            <ControlledDateTimePicker
                                name="interviewEnd"
                                control={control}
                                label="Interview End Date"
                                disabled={!startDate}
                                minDateTime={startDate}
                                maxDateTime={maxEndDate}
                                required
                            />
                        </Grid>
                    <Grid size={{ xs: 12, md: 4 }}>
                        <ControlledInput name="interviewDetails" control={control} label="Interview Details" required fullWidth />
                    </Grid>
                </Grid>

                <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
                    <Button label="Back to List" styleType="outlined" variant="primary" type="button"
                        onClick={() => navigate(`/interviews`)}
                    />
                    <Button label="Save" styleType="contained" variant="primary" type="submit" />
                </Box>
            </form>
        </Box>

    );
};

export default InterviewAdd;