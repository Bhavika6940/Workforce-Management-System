import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate, useParams } from 'react-router-dom';
import { userEditSchema, type UserEditFormData } from '../../../domain/validations/userSchema';
import { Box, Grid, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import ControlledSelect from '../common/select/ControlledSelect';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import { clearSelectedUser } from '../../../application/features/user/userSlice';
import ControlledCheckbox from '../common/checkbox/ControlledCheckbox';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useUserActions } from '../../../application/hooks/user';
import { useRoleActions } from '../../../application/hooks/role';

const UserEdit = () => {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const { id } = useParams<{ id: string}>();

    const { showMessage } = useAppSnackbar();
    const { updateUser, fetchUser }  = useUserActions();
    const { fetchAllRoles } = useRoleActions();
    const { roles } = useAppSelector((state) => state.role);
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
        const result = await updateUser(data);

        if (result.success) {
          showMessage(result.message, "success");
          navigate('/users');
        }
        else {
          showMessage(result.message, "error");
        }
    };

    useEffect(() => {
        if(id) {
            fetchUser(id);
        }
        fetchAllRoles();
        return () => {
            dispatch(clearSelectedUser());
        };
    }, [id, dispatch, fetchUser, fetchAllRoles]);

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
    <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} rowSpacing={1}>
                <Grid size={{ xs: 12, md: 12 }}>
                    <Typography variant="h5" sx={{ pb: 2, textAlign: "center"}}>
                        User Details
                </Typography>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }} sx={{ display: "none" }}>
                    <ControlledInput name="id" control={control} label="ID" required disabled fullWidth type="hidden" />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="username" control={control} label="Username" required disabled fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="firstName" control={control} label="First Name" required fullWidth />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="lastName" control={control} label="Last Name" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="email" control={control} label="Email" type="email" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledSelect 
                        name="roleIds" 
                        control={control} 
                        label="Roles" 
                        id='multi-select' 
                        multiple={true}
                        options={roles.map((role) => ({ label: role.displayName, value: role.id }))}
                        required
                    />
                </Grid>
                <Grid size={{ xs: 12, md: 12 }}>
                    <ControlledCheckbox name="isActive" control={control} label="Is Active"/>
                </Grid>
            </Grid>   
            <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                <Button label="Back to List" styleType="outlined" variant="primary" type="button" 
                    onClick={() => navigate(`/users`)}    
                />
                <Button label="Save" styleType="contained" variant="primary" type="submit" />
            </Box>  
            </form>
    </Box>
    );
};

export default UserEdit;