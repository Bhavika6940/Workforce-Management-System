import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate } from 'react-router-dom';
import  { applicantEditSchema,  type ApplicantEditFormData, } from '../../../domain/validations/applicantSchema';
import { Box, Grid, } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import { clearSelectedApplicant } from '../../../application/features/applicant/applicantSlice';
import ControlledCheckbox from '../common/checkbox/ControlledCheckbox';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useApplicantActions } from '../../../application/hooks/applicant';

export interface ApplicantEditProps {
    id: string
}

const ApplicantEdit: React.FC<ApplicantEditProps> = ({ id }) => {
 
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const { showMessage } = useAppSnackbar();
  const { fetchApplicant, updateApplicant } = useApplicantActions();
  const { selectedApplicant } = useAppSelector((state) => state.applicant);
  const { control, handleSubmit, reset } = useForm<ApplicantEditFormData>({ resolver: zodResolver(applicantEditSchema),
    defaultValues: {
        id: 0,
        firstName: '',
        middleName: '',
        lastName: '',
        email: '',
        phone: '',
        alternatePhone: '',
        technologyStack: '',
        totalExperience: '',
  }});

  const onSubmit = async (data: ApplicantEditFormData) => {
    const result = await updateApplicant(data);
        if (result.success) {
            showMessage(result.message, "success");
            navigate('/applicants');
        }
        else {
            showMessage(result.message, "error");
        }
     }

    useEffect(() => {
        if(id) {
            fetchApplicant(id);
        }
        return () => {
            dispatch(clearSelectedApplicant());
        };
    }, [dispatch, fetchApplicant, id]);

    useEffect(() => {
        if(selectedApplicant) {
            reset({
                id: selectedApplicant.id,
                firstName: selectedApplicant.firstName,
                middleName: selectedApplicant.middleName,
                lastName: selectedApplicant.lastName,
                email: selectedApplicant.email,
                phone: selectedApplicant.phone,
                alternatePhone: selectedApplicant.alternatePhone,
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
                <Grid size={{ xs: 12, md: 4 }} sx={{ display: 'none' }}>
                    <ControlledInput name="id" control={control} label="ID" required disabled fullWidth type="hidden" />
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
                    <ControlledInput name="alternatePhone" control={control} label="Alternate Phone Number" fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                    <ControlledInput name="totalExperience" control={control} label="Total Experience" fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 8 }}>
                    <ControlledInput name="technologyStack" control={control} label="Technology Stack" multiline={true} rows={2} required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 12 }}>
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