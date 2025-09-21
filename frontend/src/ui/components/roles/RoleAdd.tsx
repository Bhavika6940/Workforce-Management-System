import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch } from '../../../application/store/hook';
import { createRole } from '../../../application/features/role/roleThunk';
import { useNavigate } from 'react-router-dom';
import { roleAddSchema, type RoleAddFormData } from '../../../domain/validations/roleSchema';
import { Box, Grid, Paper, Typography } from '@mui/material';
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
    const result = await dispatch(createRole(data)).unwrap();
    if (result.success) {
      showMessage(result.message, "success");
      navigate('/roles');
    }
    else {
      showMessage(result.message, "error");
    }
  };

  return (
       <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, min: "100%", maxWidth: 800, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                Role Details
            </Typography>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2}>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="name" control={control} label="Role Name" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="displayName" control={control} label="Role Display Name" required fullWidth />
                    </Grid>
                </Grid>   
                <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                    <Button label="Back to List" styleType="outlined" variant="primary" type="button" 
                        onClick={() => navigate(`/roles`)}    
                    />
                    <Button label="Save" styleType="contained" variant="primary" type="submit" />
                </Box>  
            </form>
        </Paper>
    </Box>       

  );
};

export default RoleAdd;