import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate } from 'react-router-dom';
import { userAddSchema, type UserAddFormData } from '../../../domain/validations/userSchema';
import { Box, Grid, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import ControlledSelect from '../common/select/ControlledSelect';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useUserActions } from '../../../application/hooks/user';
import { useRoleActions } from '../../../application/hooks/role';

const UserAdd = () => {

  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  
  const { showMessage } = useAppSnackbar();
  const { createUser } = useUserActions(); 
  const { fetchAllRoles } = useRoleActions();
  const { roles } = useAppSelector((state) => state.role);
  const { control, handleSubmit } = useForm<UserAddFormData>({ resolver: zodResolver(userAddSchema),
    defaultValues: {
        username: '',
        firstName: '',
        lastName: '',
        password: '',
        email: '',
        roleIds: []
  }});

  const onSubmit = async (data: UserAddFormData) => {
    const result = await createUser(data);

    if(result.success){
        showMessage(result.message, "success");
        navigate('/users');
    }
    else {
        showMessage(result.message, "error");
    }
  };

  useEffect(() => {
      fetchAllRoles();
  }, [dispatch, fetchAllRoles]);

  return (
    <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} rowSpacing={1}>
                <Grid size={{ xs: 12, md: 12 }}>
                    <Typography variant="h5" sx={{ pb: 2, textAlign: "center"}}>
                        User Details
                    </Typography>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="username" control={control} label="Username" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="firstName" control={control} label="First Name" required fullWidth />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="lastName" control={control} label="Last Name" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="password" control={control} label="Password" required fullWidth/>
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

export default UserAdd;
