import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { fetchUser, updateUser } from '../../../application/features/user/userThunk';
import { useNavigate, useParams } from 'react-router-dom';
import { userEditSchema, type UserEditFormData } from '../../../domain/validations/userSchema';
import { Box, Grid, Paper, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import ControlledSelect from '../common/select/ControlledSelect';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import { clearSelectedUser } from '../../../application/features/user/userSlice';
import { fetchAllRoles } from '../../../application/features/role/roleThunk';
import ControlledCheckbox from '../common/checkbox/ControlledCheckbox';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';

const UserEdit = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const { showMessage } = useAppSnackbar();
  const { roles } = useAppSelector((state) => state.role);
  const { id } = useParams<{ id: string}>();
  const { selectedUser } = useAppSelector((state) => state.user);
  const { control, handleSubmit, reset } = useForm<UserEditFormData>({ resolver: zodResolver(userEditSchema),
    defaultValues: {
        id: 0,
        username: '',
        firstName: '',
        lastName: '',
        email: '',
        roleIds: []
  }});

  const onSubmit = async (data: UserEditFormData) => {
  const result = await dispatch(updateUser(data)).unwrap();
    if (result.success) {
      showMessage(result.message, "success");
      navigate('/users', {state: {message: result.message }});
    }
    else {
      showMessage(result.message, "error");
    }
  };

    useEffect(() => {
        if(id) {
            dispatch(fetchUser(id));
        }
        dispatch(fetchAllRoles());
        return () => {
            dispatch(clearSelectedUser());
        };
    }, [id, dispatch]);

    useEffect(() => {
        if(selectedUser) {
            reset({
                id: selectedUser.id,
                username: selectedUser.username,
                firstName: selectedUser.firstName,
                lastName: selectedUser.lastName,
                email: selectedUser.email,
                roleIds: selectedUser.roles.map(role => role.id),
                isActive: selectedUser.isActive,
            })
        }
    }, [selectedUser, reset]);

  return (
    <Box sx={{ p: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <Paper elevation={3} sx={{ p: 4, min: "100%", maxWidth: 800, borderRadius: 2, textAlign: "left" }}>
            <Typography variant="h5" gutterBottom sx={{ pb: 2, textAlign: "center"}}>
                User Details
            </Typography>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2}>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="id" control={control} label="ID" required disabled fullWidth />
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="username" control={control} label="Username" required disabled fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="firstName" control={control} label="First Name" required fullWidth />
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="lastName" control={control} label="Last Name" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledInput name="email" control={control} label="Email" type="email" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                        <ControlledSelect name="roleIds"control={control} label="Roles" id='multi-select' multiple={true}
                            options={roles.map((role) => ({ label: role.displayName, value: role.id }))}
                        />
                    </Grid>
                </Grid>   
                <ControlledCheckbox name="isActive" control={control} label="Is Active"/>
                <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                    <Button label="Back to List" styleType="outlined" variant="primary" type="button" 
                        onClick={() => navigate(`/users`)}    
                    />
                    <Button label="Save" styleType="contained" variant="primary" type="submit" />
                </Box>  
            </form>
        </Paper>
    </Box>
  );
};

export default UserEdit;