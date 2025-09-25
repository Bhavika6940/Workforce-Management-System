import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { createApplicantEvaluation } from '../../../application/features/applicantEvaluation/applicantEvaluationThunk';
import { useNavigate } from 'react-router-dom';
import { applicantEvaluationAddSchema, type ApplicantEvaluationAddFormData } from '../../../domain/validations/applicantEvaluationSchema';
import { Box, Grid, Typography } from '@mui/material';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import ControlledSelect from '../common/select/ControlledSelect';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { fetchAllApplicant } from '../../../application/features/applicant/applicantThunk';
import { fetchAllJobCodes } from '../../../application/features/job/jobThunk';
import { useUserActions } from '../../../application/hooks/user';

const ApplicantEvaluationAdd = () => {

  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { showMessage } = useAppSnackbar();
  const { fetchAllUsers } = useUserActions();
  const { allUsers } = useAppSelector((state) => state.user);
  const { allApplicants } = useAppSelector((state) => state.applicant);
  const { allJobCodes } = useAppSelector((state) => state.job);
  
  const { control, handleSubmit } = useForm<ApplicantEvaluationAddFormData>({ resolver: zodResolver(applicantEvaluationAddSchema),
    defaultValues: {
        hiringManagerId: 0,
        applicantId: 0,
        jobId: 0,
  }});

  const onSubmit = async (data: ApplicantEvaluationAddFormData) => {
    const result = await dispatch(createApplicantEvaluation(data));
    if (createApplicantEvaluation.fulfilled.match(result)) {
      showMessage(result.payload.message, "success");
      navigate('/applicantEvaluations');
    }
    else {
      showMessage(result.payload as string, "error");
    }
  };

  useEffect(() => {
      fetchAllUsers();
      dispatch(fetchAllApplicant());
      dispatch(fetchAllJobCodes());
  }, [dispatch, fetchAllUsers]);

  return (
    <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} rowSpacing={1}>
                <Grid size={{ xs: 12, md: 12 }}>
                    <Typography variant="h5" sx={{ pb: 2, textAlign: "center"}}>
                       Assign Applicant For Evaluation
                    </Typography>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <Box sx={{ minWidth: 350  }}>
                        <ControlledSelect 
                            name="hiringManagerId"
                            control={control}
                            label="User List" 
                            id='select-statusCodeId'
                            options={allUsers.map((user) => ({ label: user.fullName, value: user.id 
                        }))}
                        />  
                    </Box>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <Box sx={{ minWidth: 350  }}>
                        <ControlledSelect 
                            name="applicantId"
                            control={control}
                            label="Applicants List" 
                            id='select-statusCodeId'
                            options={allApplicants.map((applicant) => ({ label: applicant.applicantName, value: applicant.id 
                        }))}
                        />  
                    </Box>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <Box sx={{ minWidth: 350  }}>
                        <ControlledSelect 
                            name="jobId"
                            control={control}
                            label="Job Codes List" 
                            id='select-statusCodeId'
                            options={allJobCodes.map((jobCode) => ({ label: jobCode.jobCode, value: jobCode.id 
                        }))}
                        />  
                    </Box>                
                </Grid>
            </Grid>   

            <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                <Button label="Back to List" styleType="outlined" variant="primary" type="button" 
                    onClick={() => navigate(`/applicantEvaluations`)}    
                />
                <Button label="Save" styleType="contained" variant="primary" type="submit" />
            </Box>  
            </form>
    </Box>       

  );
};

export default ApplicantEvaluationAdd;
