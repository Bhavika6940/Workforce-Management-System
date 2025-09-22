import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { createMasterCode, fetchAllCodeTypesMasterCodes } from '../../../application/features/masterCode/masterCodeThunk';
import { useNavigate } from 'react-router-dom';
import { masterCodeAddSchema, type MasterCodeAddFormData } from '../../../domain/validations/masterCodeSchema';
import { Box, Grid, Paper, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useEffect } from 'react';
import ControlledSelect from '../common/select/ControlledSelect';

const MasterCodeAdd = () => {

  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { showMessage } = useAppSnackbar();
  const { masterCodeAllTypes } = useAppSelector((state) => state.masterCode);
  const { control, handleSubmit } = useForm<MasterCodeAddFormData>({ resolver: zodResolver(masterCodeAddSchema),
    defaultValues: {
        codeType: '',
        codeName: '',
        displayName: '',
        sortOrder: 0
  }});

  const onSubmit = async (data: MasterCodeAddFormData) => {
    const result = await dispatch(createMasterCode(data)).unwrap();
    if (result.success) {
      showMessage(result.message, "success");
      navigate('/mastercodes');
    }
    else {
      showMessage(result.message, "error");
    }
  };

  useEffect(() => {
    dispatch(fetchAllCodeTypesMasterCodes());
  }, [dispatch]);

  console.log("masterCodeAllTypes", masterCodeAllTypes);

  return (
       <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, min: "100%", maxWidth: 800, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                MasterCode Details
            </Typography>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2}>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledSelect name="codeType" control={control} label="CodeType" id="codeType" 
                          options={masterCodeAllTypes.map((masterCode) => ({ label: masterCode, value: masterCode }))} 
                        />
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="codeName" control={control} label="Code name" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="displayName" control={control} label="Display Name" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="sortOrder" control={control} label="Sort Order" type="number" required fullWidth/>
                    </Grid>
                </Grid>   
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

export default MasterCodeAdd;
