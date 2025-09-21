import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { fetchRole, updateRole } from '../../../application/features/role/roleThunk';
import { useNavigate, useParams } from 'react-router-dom';
import  { roleEditSchema, type RoleEditFormData } from '../../../domain/validations/roleSchema';
import { Box, Grid, Paper, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import { clearSelectedRole } from '../../../application/features/role/roleSlice';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import ControlledCheckbox from '../common/checkbox/ControlledCheckbox';
import { permission } from 'process';
import type { EditRoleDto } from '../../../domain/dto/role.dto';

const RoleEdit = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const { showMessage } = useAppSnackbar();
  const { id } = useParams<{ id: string}>();
  const { selectedRole } = useAppSelector((state) => state.role);
  const { control, handleSubmit, reset } = useForm<RoleEditFormData>({ resolver: zodResolver(roleEditSchema),
    defaultValues: {
        id: 0,
        displayName: '',
  }});

  const onSubmit = async (data: RoleEditFormData) => {
    const payload : EditRoleDto = {
        id: data.id,
        displayName: data.displayName,
        isActive: data.isActive,
        permissions: selectedRole?.permissions
            .map((permission) => ({
                permissionId: permission.permissionId, 
                isActive: permission.isActive
            })) ?? []
    }

    console.log(payload);
    const result = await dispatch(updateRole(payload)).unwrap();
        if (result.success) {
        showMessage(result.message, "success");
        navigate('/roles', {state: {message: result.message }});
        }
        else {
        showMessage(result.message, "error");
        }
  };

    useEffect(() => {
        if(id) {
            dispatch(fetchRole(id));
        }
        return () => {
            dispatch(clearSelectedRole());
        };
    }, [id, dispatch]);

    useEffect(() => {
        if(selectedRole) {
            reset({
                id: selectedRole.id,
                displayName: selectedRole.displayName,
                isActive: selectedRole.isActive
            })
        }
    }, [selectedRole, reset]);

  return (
    <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, min: "100%", maxWidth: 800, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                Role Details
            </Typography>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2}>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="id" control={control} label="ID" required disabled fullWidth />
                    </Grid>
                   <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="displayName" control={control} label="Role Code" required fullWidth/>
                    </Grid>
                </Grid>   
                <ControlledCheckbox name="isActive" control={control} label="Is Active"/>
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

export default RoleEdit;