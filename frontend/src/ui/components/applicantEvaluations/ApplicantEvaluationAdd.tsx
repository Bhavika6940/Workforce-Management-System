import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate } from 'react-router-dom';
import { applicantEvaluationAddSchema, type ApplicantEvaluationAddFormData } from '../../../domain/validations/applicantEvaluationSchema';
import { Box, Grid, Paper, Typography } from '@mui/material';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import ControlledSelect from '../common/select/ControlledSelect';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { fetchAllLinkedJobApplicants } from '../../../application/features/applicant/applicantThunk';
import { useUserActions } from '../../../application/hooks/user';
import { useApplicantEvaluationActions } from '../../../application/hooks/applicantEvaluation';
import { RoleConstant } from '../../../domain/shared/constants';

const ApplicantEvaluationAdd = () => {

    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { showMessage } = useAppSnackbar();
    const { fetchUsersByRoles } = useUserActions();
    const { createApplicantEvaluation } = useApplicantEvaluationActions();
    const { allUsersByRoles } = useAppSelector((state) => state.user);
    const { allLinkedJobApplicants } = useAppSelector((state) => state.applicant);

    const { control, handleSubmit, setValue, watch } = useForm<ApplicantEvaluationAddFormData>({
        resolver: zodResolver(applicantEvaluationAddSchema),
        defaultValues: {
            hiringManagerId: 0,
            applicantId: 0,
            jobId: 0,
        }
    });

    const onSubmit = async (data: ApplicantEvaluationAddFormData) => {
        const result = await createApplicantEvaluation(data);
        if (result.success) {
            showMessage(result.message, "success");
            navigate('/applicantEvaluations');
        }
        else {
            showMessage(result.message, "error");
        }
    };

    useEffect(() => {
        fetchUsersByRoles([RoleConstant.HiringManager]);
        dispatch(fetchAllLinkedJobApplicants());
    }, [dispatch, fetchUsersByRoles]);

    const selectedApplicantId = watch('applicantId');

    useEffect(() => {
        if (selectedApplicantId) {
            const mapping = allLinkedJobApplicants.find(
                (a) => a.applicantId === selectedApplicantId
            )
            if (mapping) {
                setValue("jobId", mapping.job.id);
            }
        }
    }, [selectedApplicantId, allLinkedJobApplicants, setValue, dispatch])

    var job = allLinkedJobApplicants[0]?.job;

    const jobDetails = [
        { label: "Job Code", value: job?.jobCode },
        { label: "Title", value: job?.title },
        { label: "Department", value: job?.department },
        { label: "Location", value: job?.location },
        { label: "Salary", value: job?.salary },
        { label: "Status", value: job?.status },
        { label: "Is Active", value: !!job?.isActive ? "Yes" : "No" },
    ];

    return (
        <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2} rowSpacing={1} sx={{ width: "100%" }}>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <Typography variant="h5" sx={{ pb: 2, textAlign: 'center' }}>
                            Assign Applicant For Evaluation
                        </Typography>
                    </Grid>
                    <Grid size={{ xs: 12, md: 4 }}>
                        <ControlledSelect
                            name="applicantId"
                            control={control}
                            label="Choose Applicant"
                            id='select-applicantId'
                            options={allLinkedJobApplicants.map((applicant) => ({
                                label: applicant.applicantName,
                                value: applicant.applicantId
                            }))}
                            required
                        />
                    </Grid>
                    <Grid size={{ xs: 12, md: 4 }}>
                        <ControlledSelect
                            name="hiringManagerId"
                            control={control}
                            label="Choose Assigning User"
                            id='select-hiringManagerId'
                            options={allUsersByRoles.map((user) => ({
                                label: user.fullName,
                                value: user.id
                            }))}
                            required
                        />
                    </Grid>
                    <Grid container size={{ xs: 12, md: 4 }} sx={{ alignItems: "flex-end", height: "70px" }}>
                        <Grid>
                            <Button label="Save" styleType="contained" variant="primary" type="submit" />
                        </Grid>
                        <Grid>
                            <Button label="Back to List" styleType="outlined" variant="primary" type="button" onClick={() => navigate(`/applicantEvaluations`)}/> 
                        </Grid>
                    </Grid>
                    <Grid size={{ xs: 12, md: 12 }}>
                        {selectedApplicantId !==0 &&
                            <Box sx={{ py: 2, px: 0 }}>
                                <Paper elevation={3} sx={{ p: 3, borderRadius: 3 }}>
                                    <Grid container sx={{ width: "100%" }}>
                                        <Grid size={{ xs: 12, md: 6 }} >
                                            <Typography variant="subtitle1" color="text.primary" sx={{ pb: 2 }}>Applicant Linked Job Details</Typography>
                                        </Grid>
                                        <Grid container spacing={2} sx={{ width: "100%" }}>
                                            {jobDetails.map((item) => (
                                                <Grid size={{ xs: 12, md: 4 }}>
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
                                            <Grid size={{ xs: 12, md: 12 }}>
                                                <Box>
                                                    <Typography variant="subtitle2" color="text.secondary">
                                                        Job Description
                                                    </Typography>
                                                    <Typography variant="body1">
                                                        {job?.jobDescription}
                                                    </Typography>
                                                </Box>                                           
                                            </Grid>
                                        </Grid>
                                    </Grid>
                                </Paper>
                            </Box>
                        }
                    </Grid>
                </Grid>
            </form>
        </Box>
    );
};

export default ApplicantEvaluationAdd;
