import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useAppDispatch, useAppSelector } from '../../../application/store/hook';
import { useNavigate, useParams } from 'react-router-dom';
import { educationAddSchema, type EducationAddFormData } from '../../../domain/validations/educationSchema';
import { Box, Grid, Typography } from '@mui/material';
import ControlledInput from '../common/input/ControlledInput';
import Button from '../common/button/Button';
import { useEffect } from 'react';
import ControlledSelect from '../common/select/ControlledSelect';
import { useAppSnackbar } from '../../../application/hooks/useAppSnackbar';
import { useEducationActions } from '../../../application/hooks/education';
import { useMasterCodeActions } from '../../../application/hooks/masterCode';
import { MasterCodeTypeConstant } from '../../../domain/shared/constants';
import ControlledDatePicker from '../common/datePicker/ControlledDatePicker';

export interface EducationAddProps {
    applicantId: number;
}

const EducationAdd: React.FC<EducationAddProps> = ({ applicantId }) => {

  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { id } = useParams<{ id: string}>();
  const numApplicantId = applicantId ?? Number(id);

  const { showMessage } = useAppSnackbar();
  const { createEducation } = useEducationActions(); 
  const { fetchCodeTypeMasterCode } = useMasterCodeActions();
  const { masterCodeTypes } = useAppSelector((state) => state.masterCode);
  const educationList = masterCodeTypes?.[MasterCodeTypeConstant.Education] ?? [];
  
  const { control, handleSubmit, setValue, reset, watch } = useForm<EducationAddFormData>({ resolver: zodResolver(educationAddSchema),
    defaultValues: {
        applicantId: 0,
        educationCodeId: 0,
        specialization: '',
        schoolOrInstituteName: '',
        boardOrUniversity: '',
        percentage: '',
        cgpa: '',
        grade: '',
  }});
  const startDate = watch('startDate');
  
  const onSubmit = async (data: EducationAddFormData) => {
    const result = await createEducation(data);

    if(result.success){
        showMessage(result.message, "success");
        reset({
            applicantId: numApplicantId,
            educationCodeId: 0,
            specialization: '',
            schoolOrInstituteName: '',
            boardOrUniversity: '',
            percentage: '',
            cgpa: '',
            grade: '',
        });
    }
    else {
        showMessage(result.message, "error");
    }
  };

  useEffect(() => {
    if (numApplicantId) {
        setValue("applicantId", numApplicantId);
    }

    fetchCodeTypeMasterCode([MasterCodeTypeConstant.Education]);
  }, [dispatch, fetchCodeTypeMasterCode, setValue, numApplicantId]);

  return (
    <Box sx={{ px: 4, py: 2, display: "flex", justifyContent: "center", alignItems: "center" }}>
       {numApplicantId === 0 ? (
        <Grid size={{ xs: 12, md: 12 }} sx={{ textAlign: "center" }}>
            <Box sx={{ p: 4 }}>
                <Typography variant="body1" color="textSecondary">
                    Invalid applicant id please check the details of applicant or edit the education details from applicant edit.
                </Typography>
            </Box>
        </Grid>
        ) : (
         <Grid container sx={{ p: 0 }}>
            <form onSubmit={handleSubmit(onSubmit)}>
                <Grid container spacing={2} rowSpacing={1}>
                    <Grid size={{ xs: 12, md: 12 }}>
                        <Typography variant="h5" sx={{ pb: 2, textAlign: "center"}}>
                            Add Education Details
                        </Typography>
                    </Grid>
                    <Grid size={{ xs: 12, md: 3 }} sx={{ display: "none" }}>
                        <ControlledInput name="applicantId" control={control} label="Applicant Id" type="hidden" fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 3 }}>
                        <ControlledSelect 
                            name="educationCodeId" 
                            control={control} 
                            label="Education Type"
                            id="select-educationCodeId" 
                            options={educationList.map((masterCode) => ({ label: masterCode.displayName, value: masterCode.id }))}
                            required
                        />
                    </Grid>
                    <Grid size={{ xs: 12, md: 3 }}>
                        <ControlledInput name="specialization" control={control} label="Specialization" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 3 }}>
                        <ControlledInput name="schoolOrInstituteName" control={control} label="School / InstituteName" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 3 }}>
                        <ControlledInput name="boardOrUniversity" control={control} label="Board / University" required fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 3 }}>
                        <ControlledInput name="percentage" control={control} label="Percentage" fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 3 }}>
                        <ControlledInput name="cgpa" control={control} label="CGPA" fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 3 }}>
                        <ControlledInput name="grade" control={control} label="Grade" fullWidth/>
                    </Grid>
                    <Grid size={{ xs: 12, md: 3 }}>
                        <ControlledDatePicker
                            name="startDate"
                            control={control}
                            label="Start Date"
                            maxDate={new Date()}
                        />
                    </Grid>
                    <Grid size={{ xs: 12, md: 3 }}>
                        <ControlledDatePicker
                            name="endDate"
                            control={control}
                            label="End Date"
                            minDate={startDate}
                            maxDate={new Date()}
                        />
                    </Grid>
                </Grid>   
                <Box gap={1} sx={{ pt: 2, display: "flex", justifyContent: "center", alignItems:"center"}}>
                    <Button 
                        label="Back to List" 
                        styleType="outlined" 
                        variant="primary" 
                        type="button" 
                        onClick={() => navigate(`/applicants`)}    
                    />
                    <Button label="Save" styleType="contained" variant="primary" type="submit" />
                </Box>  
            </form>
            <Box sx={{ width: "100%" }}>
            </Box>
         </Grid>   
        )}
    </Box>       
  );
};

export default EducationAdd;
