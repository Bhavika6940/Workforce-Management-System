import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate, useParams } from 'react-router-dom';
import { applicantEvaluationEditSchema, type ApplicantEvaluationEditFormData } from '../../../domain/validations/applicantEvaluationSchema';
import { Box, Grid, Typography } from '@mui/material';
import { useEffect } from 'react';
import { clearSelectedApplicantEvaluation } from '../../../application/features/applicantEvaluation/applicantEvaluationSlice';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import ControlledInput from '../common/input/ControlledInput';
import ControlledSelect from '../common/select/ControlledSelect';
import Button from '../common/button/Button';
import ControlledCheckbox from '../common/checkbox/ControlledCheckbox';
import { MasterCodeTypeConstant, RoleConstant } from '../../../domain/shared/constants';
import { useMasterCodeActions } from '../../../application/hooks/masterCode';
import { useApplicantEvaluationActions } from '../../../application/hooks/applicantEvaluation';
import { useUserActions } from '../../../application/hooks/user';


const ApplicantEvaluationEdit = () => {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const { id } = useParams<{ id: string}>();
    const { showMessage } = useAppSnackbar();
    const { fetchCodeTypeMasterCode } = useMasterCodeActions();
    const { fetchUsersByRoles } = useUserActions();
    const { fetchApplicantEvaluation, updateApplicantEvaluation } = useApplicantEvaluationActions();
    const { allUsersByRoles } = useAppSelector((state) => state.user);
    const { selectedApplicantEvaluation } = useAppSelector((state) => state.applicantEvaluation);
    const { masterCodeTypes } = useAppSelector((state) => state.masterCode);
    const applicantEvaluationList = masterCodeTypes?.[MasterCodeTypeConstant.ApplicantEvaluation] ?? [];
    const { control, handleSubmit, reset } = useForm<ApplicantEvaluationEditFormData>({ resolver: zodResolver(applicantEvaluationEditSchema),
        defaultValues: {
            id: 0,
            hiringManagerId: 0,
            statusCodeId: 0,
            isActive: false
        }
    });

    const onSubmit = async (data: ApplicantEvaluationEditFormData) => {       
        const result = await updateApplicantEvaluation(data);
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
        if(id) {
            fetchApplicantEvaluation(id);
        }
        fetchCodeTypeMasterCode([MasterCodeTypeConstant.ApplicantEvaluation]);
        return () => {
            dispatch(clearSelectedApplicantEvaluation());
        };
    }, [dispatch, fetchUsersByRoles, fetchApplicantEvaluation, fetchCodeTypeMasterCode, id]);

    useEffect(() => {
        if(selectedApplicantEvaluation) {
            reset({
                id: selectedApplicantEvaluation.id,
                hiringManagerId: selectedApplicantEvaluation.hiringManagerId,
                statusCodeId: selectedApplicantEvaluation.statusCodeId,
                isActive: selectedApplicantEvaluation.isActive
            })
        }
    }, [selectedApplicantEvaluation, reset]);

    return (
        <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2} rowSpacing={1}>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <Typography variant="h5" sx={{ pb: 2, textAlign: "center"}}>
                            Update Applicant Evaluation Details
                        </Typography>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }} sx={{ display: "none" }}>
                        <ControlledInput name="id" control={control} label="ID" required disabled fullWidth type="hidden" />
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <Box sx={{ minWidth: 350  }}>
                            <ControlledSelect
                                name="hiringManagerId"
                                control={control}
                                label="Choose Assigning User"
                                id='select-hiringManagerId'
                                options={allUsersByRoles.map((user) => ({ label: user.fullName, value: user.id }))}
                                required
                            /> 
                        </Box>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <Box sx={{ minWidth: 350  }}>
                            <ControlledSelect 
                                name="statusCodeId"
                                control={control}
                                label="Status" 
                                id='select-statusCodeId'
                                options={applicantEvaluationList.map((masterCode) => ({ label: masterCode.displayName, value: masterCode.id }))}
                                disabled
                            />  
                        </Box>
                    </Grid>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <ControlledCheckbox name="isActive" control={control} label="Is Active"/>
                    </Grid>
                </Grid>   
                <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                    <Button 
                        label="Back to List" 
                        styleType="outlined" 
                        variant="primary" 
                        type="button" 
                        onClick={() => navigate(`/applicantEvaluations`)}    
                    />
                    <Button label="Save" styleType="contained" variant="primary" type="submit" />
                </Box>  
            </form>
        </Box>
  );
};

export default ApplicantEvaluationEdit;