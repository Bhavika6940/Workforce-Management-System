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
import ControlledDatePicker from '../common/datePicker/ControlledDatePicker';
import ControlledSelect from '../common/select/ControlledSelect';
import { MasterCodeIdConstant, MasterCodeTypeConstant } from '../../../domain/shared/constants';
import { useMasterCodeActions } from '../../../application/hooks/masterCode';

export interface ApplicantEditProps {
    id: string;
}

const ApplicantEdit: React.FC<ApplicantEditProps> = ({ id }) => {
 
    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const { showMessage } = useAppSnackbar();
    const { fetchApplicant, updateApplicant } = useApplicantActions();
    const { fetchCodeTypeMasterCode } = useMasterCodeActions();
    const { selectedApplicant } = useAppSelector((state) => state.applicant);
    const { masterCodeTypes } = useAppSelector((state) => state.masterCode);
    const identificationTypeList = masterCodeTypes?.[MasterCodeTypeConstant.IdentificationType] ?? [];
    const cityList = masterCodeTypes?.[MasterCodeTypeConstant.City] ?? [];
    const stateList = masterCodeTypes?.[MasterCodeTypeConstant.State] ?? [];
    const countryList = masterCodeTypes?.[MasterCodeTypeConstant.Country] ?? [];

    const { control, handleSubmit, reset, watch } = useForm<ApplicantEditFormData>({ resolver: zodResolver(applicantEditSchema),
        defaultValues: {
            id: 0,
            firstName: '',
            middleName: '',
            lastName: '',
            email: '',
            phone: '',
            alternatePhone: '',
            dob: new Date(),
            pan: '',
            addressLine1: '',
            addressLine2: '',
            identificationId: 0,
            identificationNumber: '',
            cityId: 0,
            otherCity: '',
            pinCode: '',
            stateId: 0,
            otherState: '',
            countryId: 0,
            otherCountry: '',
            technologyStack: '',
            totalExperience: '',
    }});

    const [cityId, stateId, countryId] = watch(['cityId', 'stateId', 'countryId']);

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

            const dobString = selectedApplicant.dob; // DD-MM-YYYY
            const [day, month, year] = dobString.split("-");
            const parsedDob = new Date(`${year}-${month}-${day}`);

            reset({
                id: selectedApplicant.id,
                firstName: selectedApplicant.firstName,
                middleName: selectedApplicant.middleName,
                lastName: selectedApplicant.lastName,
                email: selectedApplicant.email,
                phone: selectedApplicant.phone,
                alternatePhone: selectedApplicant.alternatePhone ?? '',
                pan: selectedApplicant.pan,
                dob: parsedDob,
                identificationId: selectedApplicant.identificationId ?? 0,
                identificationNumber: selectedApplicant.identificationNumber ?? '',
                addressLine1: selectedApplicant.addressLine1,
                addressLine2: selectedApplicant?.addressLine2 ?? '',
                cityId: selectedApplicant.cityId,
                otherCity: selectedApplicant.otherCity ?? '',
                pinCode: selectedApplicant.pinCode,
                stateId: selectedApplicant.stateId,
                otherState: selectedApplicant.otherState ?? '',
                countryId: selectedApplicant.countryId,
                otherCountry: selectedApplicant.otherCountry ?? '',
                technologyStack: selectedApplicant.technologyStack,
                totalExperience: String(selectedApplicant.totalExperience),
                isActive: selectedApplicant.isActive
            })
        }
    }, [selectedApplicant, reset]);

    useEffect(() => {
        fetchCodeTypeMasterCode([MasterCodeTypeConstant.IdentificationType, MasterCodeTypeConstant.City, MasterCodeTypeConstant.State, MasterCodeTypeConstant.Country]);
    }, [fetchCodeTypeMasterCode]);

  return (
    <Box sx={{ px: 5, py: 1, display: "flex", justifyContent: "center", alignItems: "center" }}>
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} rowSpacing={1}>
                <Grid size={{ xs: 12, md: 4 }} sx={{ display: 'none' }}>
                    <ControlledInput name="id" control={control} label="ID" required disabled fullWidth type="hidden" />
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="firstName" control={control} label="First Name" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="middleName" control={control} label="Middle Name" fullWidth />
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="lastName" control={control} label="Last Name" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="email" control={control} label="Email" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="phone" control={control} label="Phone Number" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="alternatePhone" control={control} label="Alternate Phone Number" fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledDatePicker
                        name="dob"
                        control={control}
                        label="Date of Birth"
                        maxDate={new Date()}
                        required
                    />
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="pan" control={control} label="PAN" disabled fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledSelect 
                        name="identificationId"
                        control={control}
                        label="Identification" 
                        id="select-identificationId"
                        options={identificationTypeList.map((masterCode) => ({ label: masterCode.displayName, value: masterCode.id 
                    }))}
                    />  
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="identificationNumber" control={control} label="Identification Number" fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="addressLine1" control={control} label="Address Line 1" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="addressLine2" control={control} label="Address Line 2" fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledSelect 
                        name="cityId"
                        control={control}
                        label="City" 
                        id='select-cityId'
                        required
                        options={cityList.map((masterCode) => ({ label: masterCode.displayName, value: masterCode.id 
                    }))}
                    />  
                </Grid>
                {cityId === MasterCodeIdConstant.OTHER_CITY  && (
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="otherCity" control={control} label="Other City" fullWidth/>
                </Grid>
                )}
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="pinCode" control={control} label="PIN Code" required fullWidth/>
                </Grid>
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledSelect 
                        name="stateId"
                        control={control}
                        label="State" 
                        id='select-stateId'
                        required
                        options={stateList.map((masterCode) => ({ label: masterCode.displayName, value: masterCode.id 
                    }))}
                    />  
                </Grid>
                {stateId === MasterCodeIdConstant.OTHER_STATE  && (
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="otherState" control={control} label="Other State" fullWidth/>
                </Grid>
                )}
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledSelect 
                        name="countryId"
                        control={control}
                        label="Country" 
                        id='select-countryId'
                        required
                        options={countryList.map((masterCode) => ({ label: masterCode.displayName, value: masterCode.id 
                    }))}
                    />  
                </Grid>
                {countryId === MasterCodeIdConstant.OTHER_COUNTRY  && (
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="otherCountry" control={control} label="Other Country" fullWidth/>
                </Grid>
                )}
                <Grid size={{ xs: 12, md: 3 }}>
                    <ControlledInput name="totalExperience" control={control} label="Total Experience" fullWidth/>
                </Grid>
                <Grid size={12}>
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