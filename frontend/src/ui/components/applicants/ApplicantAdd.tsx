import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useNavigate } from 'react-router-dom';
import { applicantAddSchema, type ApplicantAddFormData } from '../../../domain/validations/applicantSchema';
import { Box, Grid, Typography } from '@mui/material';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useApplicantActions } from '../../../application/hooks/applicant';
import { useAppSelector } from '../../../application/store/hook';
import { useMasterCodeActions } from '../../../application/hooks/masterCode';
import { useEffect } from 'react';
import { MasterCodeIdConstant, MasterCodeTypeConstant } from '../../../domain/shared/constants';
import ControlledInputFileUpload from '../common/inputFileUpload/ControlledInputFileUpload';
import ControlledInput from '../common/input/ControlledInput';
import ControlledSelect from '../common/select/ControlledSelect';
import Button from '../common/button/Button';
import ControlledDatePicker from '../common/datePicker/ControlledDatePicker';

export interface ApplicantAddProps {
    onSuccess: (applicantId: number) => void;
}

const ApplicantAdd: React.FC<ApplicantAddProps> = ({ onSuccess }) => {

    const navigate = useNavigate();
    
    const { showMessage } = useAppSnackbar();
    const { createApplicant } = useApplicantActions();
    const { fetchCodeTypeMasterCode } = useMasterCodeActions();
    const { masterCodeTypes } = useAppSelector((state) => state.masterCode);

    const identificationTypeList = masterCodeTypes?.[MasterCodeTypeConstant.IdentificationType] ?? [];
    const cityList = masterCodeTypes?.[MasterCodeTypeConstant.City] ?? [];
    const stateList = masterCodeTypes?.[MasterCodeTypeConstant.State] ?? [];
    const countryList = masterCodeTypes?.[MasterCodeTypeConstant.Country] ?? [];

    const { control, handleSubmit, watch } = useForm<ApplicantAddFormData>({ resolver: zodResolver(applicantAddSchema),
        defaultValues: {
            firstName: '',
            middleName: '',
            lastName: '',
            email: '',
            phone: '',
            alternatePhone: '',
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
            resume: undefined,
            coverLetter: undefined
    }});

    const [resume, coverLetter] = watch(['resume', 'coverLetter']);
    const [cityId, stateId, countryId] = watch(['cityId', 'stateId', 'countryId']);

    const onSubmit = async (data: ApplicantAddFormData) => {
        const result = await createApplicant(data);
        if (result.success) {
            onSuccess(result.data as number);
            showMessage(result.message, "success");
        }
        else {
            showMessage(result.message as string, "error");
        }
    };

    useEffect(() => {
        fetchCodeTypeMasterCode([MasterCodeTypeConstant.IdentificationType, MasterCodeTypeConstant.City, MasterCodeTypeConstant.State, MasterCodeTypeConstant.Country]);
    }, [fetchCodeTypeMasterCode]);

    return (
        <Box sx={{ px: 8, py: 3, display: "flex", justifyContent: "center", alignItems: "center" }}>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2} rowSpacing={1}>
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
                        <ControlledInput name="pan" control={control} label="PAN" fullWidth/>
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
                </Grid>   
                <Grid container rowSpacing={1} spacing={2}>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <ControlledInputFileUpload name="resume"control={control} label="Upload Resume" accept=".pdf,.docx" multiple={false}/>
                        {resume && (
                            <Typography variant="body2" sx={{ pt: 1 }}>
                                Uploaded Resume File: {resume.name}
                            </Typography>
                        )}
                    </Grid>
                    <Grid size={{ xs: 12, md: 12 }} >
                        <ControlledInputFileUpload name="coverLetter"control={control} label="Upload Cover Letter" accept=".pdf,.docx" multiple={false}/>
                        {coverLetter && (
                            <Typography variant="body2" sx={{ pt: 1 }}>
                                Uploaded Cover Letter File: {coverLetter.name}
                            </Typography>
                        )}
                    </Grid>
                </Grid>
                
                <Box gap={1} sx={{ pt: 3, display: "flex", justifyContent: "center", alignItems:"center"}}>
                    <Button 
                        label="Back to List" 
                        styleType="outlined" 
                        variant="primary" 
                        type="button" 
                        onClick={() => navigate(`/applicants`)}    
                    />
                    <Button label="Save & Next" styleType="contained" variant="primary" type="submit" />
                </Box>  
            </form>
        </Box>       
    );
};

export default ApplicantAdd;
