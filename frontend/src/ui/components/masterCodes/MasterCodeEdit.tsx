import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { fetchMasterCode, updateMasterCode } from '../../../application/features/masterCode/masterCodeThunk';
import { useNavigate, useParams } from 'react-router-dom';
import  { masterCodeEditSchema, type MasterCodeEditFormData } from '../../../domain/validations/masterCodeSchema';
import { Box, Grid, Paper, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import { clearSelectedMasterCode } from '../../../application/features/masterCode/masterCodeSlice';
import ControlledCheckbox from '../common/checkbox/ControlledCheckbox';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';

const MasterCodeEdit = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const { showMessage } = useAppSnackbar();
  const { id } = useParams<{ id: string}>();
  const { selectedMasterCode } = useAppSelector((state) => state.masterCode);
  const { control, handleSubmit, reset } = useForm<MasterCodeEditFormData>({ resolver: zodResolver(masterCodeEditSchema),
    defaultValues: {
        id: 0,
        codeName: '',
        codeType: '',
        displayName: '',
        sortOrder: 0,
  }});

  const onSubmit = async (data: MasterCodeEditFormData) => {
  const result = await dispatch(updateMasterCode(data)).unwrap();
    if (result.success) {
      showMessage(result.message, "success");
      navigate('/mastercodes', {state: {message: result.message }});
    }
    else {
      showMessage(result.message, "error");
    }
  };

    useEffect(() => {
        if(id) {
            dispatch(fetchMasterCode(id));
        }
        return () => {
            dispatch(clearSelectedMasterCode());
        };
    }, [id, dispatch]);

    useEffect(() => {
        if(selectedMasterCode) {
            reset({
                id: selectedMasterCode.id,
                codeName: selectedMasterCode.codeName,
                codeType: selectedMasterCode.codeType,
                displayName: selectedMasterCode.displayName,
                sortOrder: selectedMasterCode.sortOrder,
                isActive: selectedMasterCode.isActive,
            })
        }
    }, [selectedMasterCode, reset]);

  return (
    <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} rowSpacing={1}>
                <Grid size={{ xs: 12, md: 12 }}>
                    <Typography variant="h5" sx={{ pb: 2, textAlign: "center"}}>
                        MasterCode Details
                    </Typography>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="id" control={control} label="ID" required disabled fullWidth />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="codeName" control={control} label="Code Name" disabled required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="codeType" control={control} label="Code Type" disabled required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="displayName" control={control} label="Display Name" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="sortOrder" control={control} label="Sort Order" type="number" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 12 }}>
                    <ControlledCheckbox name="isActive" control={control} label="Is Active"/>
                </Grid>
            </Grid>

            <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                <Button label="Back to List" styleType="outlined" variant="primary" type="button" 
                    onClick={() => navigate(`/mastercodes`)}    
                />
                <Button label="Save" styleType="contained" variant="primary" type="submit" />
            </Box>  
        </form>
    </Box>
  );
};

export default MasterCodeEdit;