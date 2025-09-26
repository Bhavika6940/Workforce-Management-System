import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { fetchApplicant, updateApplicant } from '../../../application/features/applicant/applicantThunk';
import { useNavigate } from 'react-router-dom';
import  { applicantEditSchema,  type ApplicantEditFormData, } from '../../../domain/validations/applicantSchema';
import { Box, Grid, } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import { clearSelectedApplicant } from '../../../application/features/applicant/applicantSlice';
import ControlledCheckbox from '../common/checkbox/ControlledCheckbox';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import type { EditApplicantDto } from '../../../domain/dto/applicant.dto';

export interface ApplicantEditProps {
    id: string
}

const ApplicantEdit: React.FC<ApplicantEditProps> = ({ id }) => {
 
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const { showMessage } = useAppSnackbar();
  const { selectedApplicant } = useAppSelector((state) => state.applicant);
  const { control, handleSubmit, reset } = useForm<ApplicantEditFormData>({ resolver: zodResolver(applicantEditSchema),
    defaultValues: {
        id: 0,
        firstName: '',
        middleName: '',
        lastName: '',
        email: '',
        phone: '',
        technologyStack: '',
        totalExperience: '',
  }});

  const onSubmit = async (data: ApplicantEditFormData) => {
    const payload : EditApplicantDto = {
        ...data,
        totalExperience: Number(data.totalExperience),
        middleName: data.middleName ?? ''
    };

    const result = await dispatch(updateApplicant(payload));
        if (updateApplicant.fulfilled.match(result)) {
            showMessage(result.payload.message, "success");
            navigate('/applicants');
        }
        else {
            showMessage(result.payload as string, "error");
        }
     }

    useEffect(() => {
        if(id) {
            dispatch(fetchApplicant(id));
        }
        return () => {
            dispatch(clearSelectedApplicant());
        };
    }, [id, dispatch]);

    useEffect(() => {
        if(selectedApplicant) {
            reset({
                id: selectedApplicant.id,
                firstName: selectedApplicant.firstName,
                middleName: selectedApplicant.middleName,
                lastName: selectedApplicant.lastName,
                email: selectedApplicant.email,
                phone: selectedApplicant.phone,
                technologyStack: selectedApplicant.technologyStack,
                totalExperience: String(selectedApplicant.totalExperience),
                isActive: selectedApplicant.isActive
            })
        }
    }, [selectedApplicant, reset]);

  return (
    <Box sx={{ px: 5, py: 1, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} rowSpacing={1}>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="id" control={control} label="ID" required disabled fullWidth />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="firstName" control={control} label="First Name" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="middleName" control={control} label="Middle Name" fullWidth />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="lastName" control={control} label="Last Name" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="email" control={control} label="Email" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="phone" control={control} label="Phone Number" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="technologyStack" control={control} label="Technology Stack" multiline={true} rows={4} required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="totalExperience" control={control} label="Total Experience" required fullWidth/>
                    <ControlledCheckbox name="isActive" control={control} label="Is Active"/>
                </Grid>
            </Grid>   
            <Box gap={1} sx={{ p: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                <Button label="Back to List" styleType="outlined" variant="primary" type="button" 
                    onClick={() => navigate(`/applicants`)}    
                />
                <Button label="Save" styleType="contained" variant="primary" type="submit" />
            </Box>  
        </form>
    </Box>
  );
 }

 export default ApplicantEdit;