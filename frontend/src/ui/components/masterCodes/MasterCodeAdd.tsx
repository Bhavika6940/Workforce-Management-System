import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate } from 'react-router-dom';
import { masterCodeAddSchema, type MasterCodeAddFormData } from '../../../domain/validations/masterCodeSchema';
import { Box, Grid, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useEffect } from 'react';
import ControlledSelect from '../common/select/ControlledSelect';
import { useMasterCodeActions } from '../../../application/hooks/masterCode';

const MasterCodeAdd = () => {

  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { showMessage } = useAppSnackbar();
  const { fetchAllCodeTypeMasterCodes, createMasterCode } = useMasterCodeActions();
  const { masterCodeAllTypes } = useAppSelector((state) => state.masterCode);
  const { control, handleSubmit } = useForm<MasterCodeAddFormData>({ resolver: zodResolver(masterCodeAddSchema),
    defaultValues: {
        codeType: '',
        codeName: '',
        displayName: '',
        sortOrder: 0
  }});

  const onSubmit = async (data: MasterCodeAddFormData) => {
    const result = await createMasterCode(data);
    if (result.success) {
      showMessage(result.message, "success");
      navigate('/mastercodes');
    }
    else {
      showMessage(result.message, "error");
    }
  };

  useEffect(() => {
    fetchAllCodeTypeMasterCodes();
  }, [dispatch, fetchAllCodeTypeMasterCodes]);

  return (
    <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
      <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2}>
              <Grid size={{ xs: 12, md: 12 }}>
                <Typography variant="h5" sx={{ textAlign: "center"}}>
                  MasterCode Details
                </Typography>
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
                <Box sx={{ minWidth: 350  }}>
                  <ControlledSelect 
                    name="codeType" 
                    control={control} 
                    label="CodeType" 
                    id="codeType" 
                    options={masterCodeAllTypes.map((masterCode) => ({ label: masterCode, value: masterCode }))} 
                    fullWidth={true}
                  />
                </Box>
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
                  <ControlledInput name="codeName" control={control} label="Code name" required fullWidth/>
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
                  <ControlledInput name="displayName" control={control} label="Display Name" required fullWidth/>
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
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
    </Box>       

  );
};

export default MasterCodeAdd;
