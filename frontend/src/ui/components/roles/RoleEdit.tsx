import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate, useParams } from 'react-router-dom';
import  { roleEditSchema, type RoleEditFormData } from '../../../domain/validations/roleSchema';
import { Box, Grid, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import { clearSelectedRole } from '../../../application/features/role/roleSlice';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import ControlledCheckbox from '../common/checkbox/ControlledCheckbox';
import { useRoleActions } from '../../../application/hooks/role';

const RoleEdit = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { id } = useParams<{ id: string}>();

  const { showMessage } = useAppSnackbar();
  const { fetchRole, updateRole } = useRoleActions();
  const { selectedRole } = useAppSelector((state) => state.role);
  const { control, handleSubmit, reset } = useForm<RoleEditFormData>({ resolver: zodResolver(roleEditSchema),
    defaultValues: {
        id: 0,
        displayName: '',
  }});

  const onSubmit = async (data: RoleEditFormData) => {
    const result = await updateRole(data);
    if (result.success) {
        showMessage(result.message, "success");
        navigate('/roles');
    }
    else {
        showMessage(result.message, "error");
    }
  };

    useEffect(() => {
        if(id) {
            fetchRole(id);
        }
        return () => {
            dispatch(clearSelectedRole());
        };
    }, [dispatch, fetchRole, id]);

    useEffect(() => {
        if(selectedRole) {
            reset({
                id: selectedRole.id,
                displayName: selectedRole.displayName,
                isActive: selectedRole.isActive,
                permissions: selectedRole?.permissions.map((p) => ({
                    permissionId: p.permissionId,
                    isActive: p.isActive
                }))
            })
        }
    }, [selectedRole, reset]);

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
                    <Grid size={{ xs: 12, md: 4 }} sx={{ display: "none" }}>
                        <ControlledInput name="id" control={control} label="ID" required disabled fullWidth type="hidden" />
                    </Grid>
                   <Grid size={{ xs: 12, md: 4 }}>
                        <ControlledInput name="displayName" control={control} label="Role Display Name" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 12 }}>
                         <ControlledCheckbox name="isActive" control={control} label="Is Active"/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <Typography variant="h6">Permissions</Typography>
                    </Grid>
                    <Grid container>
                        {selectedRole?.permissions.length === 0 ? 
                        (
                        <Grid size={{ xs: 12, md: 12 }}>
                            <Typography color="textSecondary">No permission assigned</Typography>
                        </Grid>
                        ) 
                        : (selectedRole?.permissions?.map((p, index) => (
                            <Grid size={{ xs: 12, md: 4 }}>
                                <ControlledCheckbox 
                                    key={p.permissionId}
                                    name={`permissions.${index}.isActive` as const} 
                                    control={control} 
                                    label={`${p.displayName}`}
                                />
                            </Grid>
                            ))
                        )
                     }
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

export default RoleEdit;