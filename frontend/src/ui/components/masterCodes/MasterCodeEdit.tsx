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
        masterCodeCode: '',
        title: '',
        department: '',
        location: '',
        masterCodeDescription: '',
        salary: 0
  }});

  const onSubmit = async (data: MasterCodeEditFormData) => {
  const result = await dispatch(updateMasterCode(data)).unwrap();
    if (result.success) {
      showMessage(result.message, "success");
      navigate('/masterCodes', {state: {message: result.message }});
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
                masterCodeCode: selectedMasterCode.masterCodeCode,
                title: selectedMasterCode.title,
                department: selectedMasterCode.department,
                location: selectedMasterCode.location,
                masterCodeDescription: selectedMasterCode.masterCodeDescription,
                salary: selectedMasterCode.salary,
                isActive: selectedMasterCode.isActive,
            })
        }
    }, [selectedMasterCode, reset]);

  return (
    <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, min: "100%", maxWidth: 800, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                MasterCode Details
            </Typography>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2}>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="id" control={control} label="ID" required disabled fullWidth />
                    </Grid>
                   <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="masterCodeCode" control={control} label="MasterCode Code" disabled required fullWidth/>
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
                        <ControlledInput name="salary" control={control} type="number" label="Salary"  required fullWidth/>
                    </Grid>
                    <Grid size={12}>
                        <ControlledInput name="masterCodeDescription" control={control} label="MasterCode Description" multiline={true} rows={4} required fullWidth/>
                    </Grid>
                </Grid>   
                <ControlledCheckbox name="isActive" control={control} label="Is Active"/>
                <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                    <Button label="Back to List" styleType="outlined" variant="primary" type="button" 
                        onClick={() => navigate(`/masterCodes`)}    
                    />
                    <Button label="Save" styleType="contained" variant="primary" type="submit" />
                </Box>  
            </form>
        </Paper>
    </Box>
  );
};

export default MasterCodeEdit;