import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch } from '../../../application/store/hook';
import { createRole } from '../../../application/features/role/roleThunk';
import { useNavigate } from 'react-router-dom';
import { roleAddSchema, type RoleAddFormData } from '../../../domain/validations/roleSchema';
import { Box, Grid, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';

const RoleAdd = () => {

  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  
  const { showMessage } = useAppSnackbar();
  const { control, handleSubmit } = useForm<RoleAddFormData>({ resolver: zodResolver(roleAddSchema),
    defaultValues: {
        name: '',
        displayName: '',
  }});

  const onSubmit = async (data: RoleAddFormData) => {
    const result = await dispatch(createRole(data));
    if (createRole.fulfilled.match(result)) {
      showMessage(result.payload.message, "success");
      navigate('/roles');
    }
    else {
      showMessage(result.payload as string, "error");
    }
  };

  return (
    <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
          <Grid container spacing={2} rowSpacing={1}>
            <Grid container spacing={2}>
              <Grid size={{ xs: 12, md: 12 }}>
                  <Typography variant="h5" sx={{ textAlign: "center"}}>
                    Role Details
                  </Typography>
              </Grid>
                <Grid size={{ xs: 12, md: 6 }}>
                    <ControlledInput name="name" control={control} label="Role Name" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 6 }}>
                    <ControlledInput name="displayName" control={control} label="Display Name" required fullWidth />
                </Grid>
            </Grid>
          </Grid>  
   
          <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
              <Button label="Back to List" styleType="outlined" variant="primary" type="button" 
                  onClick={() => navigate(`/roles`)}    
              />
              <Button label="Save" styleType="contained" variant="primary" type="submit" />
          </Box>  
        </form>
    </Box>       
  );
};

export default RoleAdd;