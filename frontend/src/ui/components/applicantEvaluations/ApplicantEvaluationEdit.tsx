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
import { MasterCodeTypeConstant, MasterCodeIdConstant } from '../../../domain/shared/constants';
import { useMasterCodeActions } from '../../../application/hooks/masterCode';
import { useApplicantEvaluationActions } from '../../../application/hooks/applicantEvaluation';


const ApplicantEvaluationEdit = () => {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const { id } = useParams<{ id: string}>();
    const { showMessage } = useAppSnackbar();
    const { fetchCodeTypeMasterCode } = useMasterCodeActions();
    const { fetchApplicantEvaluation, updateApplicantEvaluation } = useApplicantEvaluationActions();
    const { selectedApplicantEvaluation } = useAppSelector((state) => state.applicantEvaluation);
    const { masterCodeTypes } = useAppSelector((state) => state.masterCode);
    const applicantEvaluationList = masterCodeTypes?.[MasterCodeTypeConstant.ApplicantEvaluation] ?? [];
    const { control, handleSubmit, reset, watch } = useForm<ApplicantEvaluationEditFormData>({ resolver: zodResolver(applicantEvaluationEditSchema),
        defaultValues: {
            id: 0,
            rejectionReason: '',
            isActive: false
        }
    });

    const selectedStatus = watch('statusCodeId')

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
        if(id) {
            fetchApplicantEvaluation(id);
        }
        fetchCodeTypeMasterCode([MasterCodeTypeConstant.ApplicantEvaluation]);
        return () => {
            dispatch(clearSelectedApplicantEvaluation());
        };
    }, [dispatch, fetchApplicantEvaluation, fetchCodeTypeMasterCode, id]);

    useEffect(() => {
        if(selectedApplicantEvaluation) {
            reset({
                id: selectedApplicantEvaluation.id,
                statusCodeId: selectedApplicantEvaluation.statusCodeId,
                rejectionReason: selectedApplicantEvaluation.rejectionReason ?? '',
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
                            Applicant Evaluation Details
                        </Typography>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }} sx={{ display: "none" }}>
                        <ControlledInput name="id" control={control} label="ID" required disabled fullWidth type="hidden" />
                    </Grid>
                    <Grid size={{ xs: 12, md: 4 }} offset={{ md: 4 }}>
                        <Box sx={{ minWidth: 350  }}>
                            <ControlledSelect 
                                name="statusCodeId"
                                control={control}
                                label="Status" 
                                id='select-statusCodeId'
                                options={applicantEvaluationList.map((masterCode) => ({ label: masterCode.displayName, value: masterCode.id 
                            }))}
                            />  
                        </Box>
                    </Grid>

                    {selectedStatus === MasterCodeIdConstant.REJECTED_STATUS_ID && ( 
                        <Grid  size={{ xs: 12, md: 4 }} offset={{ md: 4 }}>
                            <ControlledInput
                                name="rejectionReason"
                                control={control}
                                label="Rejection Reason"
                                fullWidth
                            />
                        </Grid>
                    )}
                    <Grid size={{ xs: 12, md: 12 }} offset={{ md: 4 }}>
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