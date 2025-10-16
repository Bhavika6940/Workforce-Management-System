import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate, useParams } from 'react-router-dom';
import { interviewEditSchema, type InterviewEditFormData } from '../../../domain/validations/interviewSchema';
import { Box, Grid, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useEffect, useState } from 'react';
import { clearSelectedInterview } from '../../../application/features/interview/interviewSlice';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useInterviewActions } from '../../../application/hooks/interview';
import type { RequestInterviewScheduleDto } from '../../../domain/dto/interview.dto';
import ControlledDateTimePicker from '../common/dateTimePicker/ControlledDateTimePicker';
import { useUserActions } from '../../../application/hooks/user';
import ControlledSelect from '../common/select/ControlledSelect';
import { MasterCodeTypeConstant, RoleConstant } from '../../../domain/shared/constants';
import { useMasterCodeActions } from '../../../application/hooks/masterCode';

const InterviewEdit = () => {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const { id, roundNumber } = useParams<{ id: string; roundNumber: string}>();
    const { showMessage } = useAppSnackbar();
    const { updateInterview, fetchInterview }  = useInterviewActions();
    const { fetchUsersByRoles } = useUserActions();
    const { fetchCodeTypeMasterCode } = useMasterCodeActions();
    const { selectedInterview } = useAppSelector((state) => state.interview);
    const { allUsersByRoles } = useAppSelector((state) => state.user);
    const { masterCodeTypes } = useAppSelector((state) => state.masterCode);
    const interviewRoundList = masterCodeTypes?.[MasterCodeTypeConstant.InterviewRound] ?? [];
    
    const { control, handleSubmit, reset } = useForm<InterviewEditFormData>({ 
        resolver: zodResolver(interviewEditSchema),
        defaultValues: {
            id: 0,
            interviewerId: 0,
            interviewStart: new Date(),
            interviewEnd: new Date(),
            interviewDetails: '',
            statusCodeId: 0,
    }});
    const [isRescheduling, setIsRescheduling] = useState(false);

    const onSubmit = async (data: InterviewEditFormData) => {
        const result = await updateInterview(data);

        if (result.success) {
          showMessage(result.message, "success");
          navigate('/interviews');
        }
        else {
          showMessage(result.message, "error");
        }
    };

    useEffect(() => {
        const requestDto : RequestInterviewScheduleDto = {
            id: Number(id),
            interviewRoundNumber: Number(roundNumber)
        };

        if(requestDto) {
            fetchUsersByRoles([RoleConstant.Interviewer]);
            fetchCodeTypeMasterCode([MasterCodeTypeConstant.InterviewRound]);
            fetchInterview(requestDto);
        }
        return () => {
            dispatch(clearSelectedInterview());
        };
    }, [dispatch, fetchUsersByRoles, fetchCodeTypeMasterCode, fetchInterview, id, roundNumber]);

    useEffect(() => {
        if(selectedInterview) {
            const interviewRound = selectedInterview.interviewRounds.flatMap((round: any) => ({
                //Interview round fields
                interviewRoundId: round.id,
                interviewerId: round.interviewerId,
                interviewDetails: round.interviewDetails,
                interviewStartDateFormatted: round.interviewStartDateFormatted,
                interviewEndDateFormatted: round.interviewEndDateFormatted,
                statusCodeId: round.statusCodeId,
            }));

            reset({
                id: interviewRound[0]?.interviewRoundId,
                interviewerId: interviewRound[0]?.interviewerId,
                interviewStart: new Date(interviewRound[0]?.interviewStartDateFormatted),
                interviewEnd: new Date(interviewRound[0]?.interviewEndDateFormatted),
                interviewDetails: interviewRound[0]?.interviewDetails,
                statusCodeId: interviewRound[0]?.statusCodeId,
            })
        }
    }, [selectedInterview, reset]);

    return (
    <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} rowSpacing={1}>
                <Grid size={{ xs: 12, md: 12 }}>
                    <Typography variant="h5" sx={{ pb: 2, textAlign: "center"}}>
                        Interview Details
                </Typography>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }} sx={{ display: "none" }}>
                    <ControlledInput name="id" control={control} label="ID" required disabled fullWidth type="hidden"  />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <Box sx={{ minWidth: 350  }}>
                        <ControlledSelect 
                            name="interviewerId" 
                            control={control} 
                            label="Interviewer" 
                            id="interviewerId-select"
                            options={allUsersByRoles.map((user) => ({ label: user.fullName, value: user.id }))}
                            required
                        />
                    </Box>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <Box sx={{ minWidth: 350  }}>
                        <ControlledSelect 
                            name="statusCodeId" 
                            control={control} 
                            label="Status" 
                            id='statusCodeId-select'
                            options={interviewRoundList.map((masterCode) => ({ label: masterCode.displayName, value: masterCode.id }))}
                            required
                        />  
                    </Box>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="interviewDetails" control={control} label="Interview Details" required fullWidth />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledDateTimePicker
                        name="interviewStart"
                        control={control}
                        label="Interview Start Date"
                        disabled={!isRescheduling}
                    />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledDateTimePicker
                        name="interviewEnd"
                        control={control}
                        label="Interview Start End"
                        disabled={!isRescheduling}
                    />
                </Grid>
                <Grid size={{ xs: 12, md: 12 }}>
                    <Button
                        label="Enable DateTime"
                        onClick={() => setIsRescheduling(true)}
                        variant="primary"
                        styleType="contained"
                    /> 
                </Grid>
            </Grid>   
            <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                <Button 
                    label="Back to List" 
                    styleType="outlined" 
                    variant="primary" 
                    type="button" 
                    onClick={() => navigate(`/interviews`)}    
                />
                <Button label="Save" styleType="contained" variant="primary" type="submit" />
            </Box>  
        </form>
    </Box>
    );
};

export default InterviewEdit;